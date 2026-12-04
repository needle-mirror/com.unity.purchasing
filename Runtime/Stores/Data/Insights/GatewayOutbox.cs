#nullable enable

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GatewayOutcome = UnityEngine.Purchasing.Stores.Data.Insights.PurchaseEventEmitter.GatewayOutcome;

namespace UnityEngine.Purchasing.Stores.Data.Insights
{
    // Holds each gateway event on disk until the gateway accepts or rejects it,
    // so events survive an outage that outlasts the app session (ULO-9804).
    // Follows the Insights module's archive delivery (Modules/Insights/V2/
    // ArchiveDelivery.cpp, ArchiveManager.cpp), so the gateway sees the same
    // behaviour from both paths:
    // - A drain pass runs every second on the main thread. It first drops
    //   events older than 10 days, then the oldest beyond 100, then sends the
    //   newest events, at most 3 at a time.
    // - One circuit breaker gates every send, so an outage or a Retry-After
    //   gives one cooldown, not one per event.
    // - A retryable failure leaves the event for a later pass; there is no
    //   attempt limit.
    // Each event is its own file, written before the first send and deleted
    // once the gateway has answered for good. The body is stored as sent, so
    // a resend carries the same event_uuid and the gateway can deduplicate it.
    internal sealed class GatewayOutbox
    {
        internal const int k_MaxEvents = 100;
        internal static readonly TimeSpan k_MaxEventAge = TimeSpan.FromDays(10);
        internal const int k_Senders = 3;
        const float k_DrainIntervalSeconds = 1;
        internal const long k_ReadRetryIntervalMs = 60 * 1000;
        const string k_EventExtension = ".evt";
        const string k_PartialExtension = ".tmp";

        sealed class Entry
        {
            public string? File;
            public byte[]? Body;
            public DateTime CreatedUtc;
            public long Sequence;
            public bool InFlight;
            public long NextReadMs;
        }

        readonly object m_Lock = new object();
        readonly List<Entry> m_Entries = new List<Entry>();
        readonly string? m_Directory;
        readonly Action<byte[], Action<GatewayOutcome, int?>> m_Send;
        readonly Func<DateTime> m_UtcNow;
        readonly Func<long> m_NowMs;
        readonly GatewayCircuitBreaker m_Breaker;
        bool m_BacklogLoaded;
        long m_NextSequence;

        internal GatewayOutbox(
            string? directory,
            Action<byte[], Action<GatewayOutcome, int?>> send,
            Func<DateTime> utcNow,
            Func<long> nowMs,
            GatewayCircuitBreaker breaker)
        {
            m_Directory = directory;
            m_Send = send;
            m_UtcNow = utcNow;
            m_NowMs = nowMs;
            m_Breaker = breaker;
        }

        // Callable from any thread: it only saves the event. The next drain pass sends it.
        internal void Enqueue(byte[] body)
        {
            // Saved under the lock, so the first pass's LoadBacklog never lists the
            // file before its entry exists and holds it twice.
            lock (m_Lock)
            {
                var file = Persist(body);
                m_Entries.Add(new Entry
                {
                    File = file,
                    Body = file == null ? body : null,
                    CreatedUtc = m_UtcNow(),
                    Sequence = m_NextSequence++
                });
            }
        }

        // Main thread only: sends go through UnityWebRequest.
        internal void Drain()
        {
            var toSend = new List<(Entry entry, byte[] body)>();
            lock (m_Lock)
            {
                if (!m_BacklogLoaded)
                {
                    m_BacklogLoaded = true;
                    LoadBacklog();
                }

                // Runs even while the breaker is open: that is when the outbox fills.
                Purge();

                var nowMs = m_NowMs();
                if (m_Breaker.IsOpen(nowMs)) return;

                var budget = k_Senders;
                foreach (var entry in m_Entries)
                {
                    if (entry.InFlight) budget--;
                }

                for (var i = m_Entries.Count - 1; i >= 0 && budget > 0; i--)
                {
                    var entry = m_Entries[i];
                    if (entry.InFlight || nowMs < entry.NextReadMs) continue;

                    var body = entry.Body ?? Read(entry.File!);
                    if (body == null)
                    {
                        // A read can fail for a while (a file locked by antivirus, iOS data
                        // protection before first unlock): left for a later pass, like the
                        // module restores a claimed archive. Tried again a minute later rather
                        // than every pass, and the age limit still bounds it.
                        if (File.Exists(entry.File))
                            entry.NextReadMs = nowMs + k_ReadRetryIntervalMs;
                        else
                            m_Entries.Remove(entry);
                        continue;
                    }

                    entry.InFlight = true;
                    toSend.Add((entry, body));
                    budget--;
                }
            }

            foreach (var (entry, body) in toSend)
            {
                m_Send(body, (outcome, retryAfterMs) => OnResult(entry, outcome, retryAfterMs));
            }
        }

        void OnResult(Entry entry, GatewayOutcome outcome, int? retryAfterMs)
        {
            lock (m_Lock)
            {
                entry.InFlight = false;
                var now = m_NowMs();
                switch (outcome)
                {
                    case GatewayOutcome.Delivered:
                        Remove(entry);
                        m_Breaker.RecordSuccess(now);
                        break;
                    case GatewayOutcome.Rejected:
                        Remove(entry);
                        // The gateway answered: a rejection is about this event, not the gateway's health.
                        m_Breaker.RecordSuccess(now);
                        break;
                    default:
                        m_Breaker.RecordFailure(now, retryAfterMs);
                        break;
                }
            }
        }

        // Newest first: drops what is older than k_MaxEventAge, then what is beyond
        // k_MaxEvents. Events being sent are left alone and do not count.
        void Purge()
        {
            m_Entries.Sort((a, b) => a.CreatedUtc != b.CreatedUtc
                ? a.CreatedUtc.CompareTo(b.CreatedUtc)
                : a.Sequence.CompareTo(b.Sequence));

            var now = m_UtcNow();
            var kept = 0;
            for (var i = m_Entries.Count - 1; i >= 0; i--)
            {
                var entry = m_Entries[i];
                if (entry.InFlight) continue;

                if (now - entry.CreatedUtc > k_MaxEventAge)
                {
                    Remove(entry);
                    continue;
                }

                if (kept >= k_MaxEvents)
                {
                    Remove(entry);
                    continue;
                }

                kept++;
            }
        }

        // Events earlier sessions left unsent, including those whose send was
        // cut short, plus files a crash left half-written (deleted).
        void LoadBacklog()
        {
            if (m_Directory == null || !Directory.Exists(m_Directory)) return;

            try
            {
                foreach (var partial in Directory.GetFiles(m_Directory, "*" + k_PartialExtension))
                {
                    Delete(partial);
                }

                // Events enqueued before this first pass are already held.
                var held = new HashSet<string>(StringComparer.Ordinal);
                foreach (var entry in m_Entries)
                {
                    if (entry.File != null) held.Add(entry.File);
                }

                var files = Directory.GetFiles(m_Directory, "*" + k_EventExtension);
                Array.Sort(files, StringComparer.Ordinal);
                foreach (var file in files)
                {
                    if (held.Contains(file)) continue;
                    m_Entries.Add(new Entry
                    {
                        File = file,
                        CreatedUtc = File.GetLastWriteTimeUtc(file),
                        Sequence = m_NextSequence++
                    });
                }
            }
            catch (Exception)
            {
                // The backlog stays on disk for a later session; this session's events are still sent.
            }
        }

        void Remove(Entry entry)
        {
            m_Entries.Remove(entry);
            Delete(entry.File);
        }

        // Written under a temporary name and renamed, so a crash mid-write never
        // leaves a truncated event for the next session to send.
        string? Persist(byte[] body)
        {
            if (m_Directory == null) return null;

            try
            {
                Directory.CreateDirectory(m_Directory);
                var name = $"{DateTime.UtcNow.Ticks:D19}-{Guid.NewGuid():N}";
                var partial = Path.Combine(m_Directory, name + k_PartialExtension);
                var file = Path.Combine(m_Directory, name + k_EventExtension);
                File.WriteAllBytes(partial, body);
                File.Move(partial, file);
                return file;
            }
            catch (Exception)
            {
                // Kept in memory only.
                return null;
            }
        }

        static byte[]? Read(string file)
        {
            try
            {
                return File.ReadAllBytes(file);
            }
            catch (Exception)
            {
                return null;
            }
        }

        static void Delete(string? file)
        {
            if (file == null) return;

            try
            {
                File.Delete(file);
            }
            catch (Exception)
            {
                // Left for the next session, which sends it again; the gateway deduplicates on event_uuid.
            }
        }

        // Runs the drain pass on the player loop, which works on every platform,
        // unlike Task.Delay.
        internal IEnumerator DrainEverySecond()
        {
            var wait = new WaitForSecondsRealtime(k_DrainIntervalSeconds);
            while (true)
            {
                try
                {
                    Drain();
                }
                catch (Exception)
                {
                    // The next pass tries again.
                }

                yield return wait;
            }
        }
    }

    // A port of the Insights module's CircuitBreaker (Modules/Insights/V2/CircuitBreaker.cpp).
    // A failure opens a window during which nothing is sent; failures during an
    // open window join it instead of stepping the back-off again. The window is
    // the server's Retry-After when given, else full-jitter exponential back-off;
    // both are capped at 10 minutes and never zero.
    internal sealed class GatewayCircuitBreaker
    {
        internal const long k_BaseIntervalMs = 120 * 1000;
        internal const long k_MaxIntervalMs = 10 * 60 * 1000;

        // Its own generator: drawing from UnityEngine.Random would shift the
        // sequence of a game that seeds it whenever the gateway is unreachable.
        readonly System.Random m_Random;
        int m_Round;
        long m_OpenUntilMs;
        bool m_PendingReset;

        internal GatewayCircuitBreaker(System.Random random)
        {
            m_Random = random;
        }

        internal bool IsOpen(long nowMs) => nowMs < m_OpenUntilMs;

        internal void RecordFailure(long nowMs, int? retryAfterMs)
        {
            if (IsOpen(nowMs))
            {
                // Still failing, so an earlier success this window no longer means recovery.
                m_PendingReset = false;

                // A Retry-After can extend the window, never shorten it.
                if (retryAfterMs.HasValue)
                {
                    m_OpenUntilMs = Math.Max(m_OpenUntilMs, nowMs + CapDelayMs(retryAfterMs.Value));
                }
                return;
            }

            // The window elapsed. If a send succeeded during it, the gateway recovered: start over.
            if (m_PendingReset)
            {
                m_Round = 0;
                m_PendingReset = false;
            }

            var openMs = retryAfterMs.HasValue ? CapDelayMs(retryAfterMs.Value) : JitteredBackoffMs(m_Round);
            m_Round++;
            // Never zero, so a failure in the same tick joins this window instead of opening another.
            m_OpenUntilMs = nowMs + Math.Max(openMs, 1);
        }

        internal void RecordSuccess(long nowMs)
        {
            // A success racing another send's failure must not clear its cooldown,
            // so the reset waits until the window closes.
            if (IsOpen(nowMs))
                m_PendingReset = true;
            else
                m_Round = 0;
        }

        internal static long CapDelayMs(long ms) => Math.Min(ms, k_MaxIntervalMs);

        internal static long BackoffCeilingMs(int round)
        {
            var ceiling = k_BaseIntervalMs;
            for (var i = 0; i < round && ceiling < k_MaxIntervalMs; i++)
            {
                ceiling <<= 1;
            }
            return CapDelayMs(ceiling);
        }

        long JitteredBackoffMs(int round)
        {
            return m_Random.Next(0, (int)BackoffCeilingMs(round) + 1);
        }
    }
}
