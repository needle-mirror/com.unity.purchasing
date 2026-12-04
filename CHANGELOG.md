# Changelog
## [5.6.2] - 2026-12-04
### Changed
- IAP revenue performance events are now persisted until delivered.

### Fixed
- Apple (StoreKit 2) - Fixed an issue where a purchase whose transaction fails StoreKit verification could be incorrectly delivered through `OnPurchasePending`. (Since Unity IAP 5.0.4)

## [5.6.1] - 2026-12-03
### Changed
- Updated the `com.unity.services.core` dependency to 1.19.1, which fixes an Editor memory leak on Unity 6000.7 and later (CoreCLR).

### Fixed
- Authoring - After the Editor reloads (for example after a script change), catalog items and routing configs keep their status in the Deployment window, such as "Deployed", instead of showing an empty status. Catalog items that match the remote and have no status from this session show "Up to date".
- Payment Providers - In Unity versions where the UI Toolkit controls are a separate built-in package, UIElements Controls (`com.unity.modules.uielementscontrols`), projects without that package failed to compile with `error CS1069: The type name 'Button' could not be found in the namespace 'UnityEngine.UIElements'`. The UI Toolkit Purchase Options UI and `GetPaymentOptionProviderUITK()` are now only available when that package is enabled. (Since Unity IAP 5.5.0)

## [5.6.0] - 2026-11-26
### Added
- Payment Providers - Added `IPaymentOptionProvider.ApplyBottomAnchoredLayout()`, `ApplyCenteredLayout()` and `ApplyAutomaticLayout()` to choose the Purchase Options UI's layout.
- Payment Providers - Added `IPaymentOptionProvider.SetLocale(string)` and `IPaymentOptionProvider.SupportedLocales`. The Purchase Options UI is now translated into English, French and Spanish and follows the device locale, the same one the checkout page uses (English otherwise); `SetLocale` overrides it. Badges are not translated.
- Payment Providers - Added a parameterless `IPaymentProvidersExtendedService.GetPaymentOptionProviderUITK()`.
- Payment Providers - Added `PurchaseFailureReason.ProductTypeNotSupported`. Subscriptions are not supported yet for Payment Providers, so purchasing one through a Payment Provider, or calling `GenerateURL` for one, now fails with this reason before any order is created. An order the server rejects for its product type (HTTP 422) fails with the same reason instead of `Unknown`, or `PurchasingUnavailable` when the compliance callback created it.

### Changed
- Fake Store - The dialog now scales with screen size and blocks clicks to the UI behind it.
- Google Play - A failed store connection is now only retried automatically for transient response codes. Others, such as `BillingUnavailable`, raise `OnStoreDisconnected` at once, and `IsRetryable` says whether calling `Connect()` again, e.g. after the user updates the Play Store, could succeed. See [Google's billing response codes](https://developer.android.com/google/play/billing/errors).
- Payment Providers - `GetPaymentOptionProviderUITK(UIDocument)` is obsolete: the UI Toolkit Purchase Options UI now renders on its own panel and ignores that `UIDocument`, so the game's style sheets no longer apply to it. To change its colors, add a style sheet with your `--color-*` overrides to its own `UIDocument`.
- Payment Providers - The Purchase Options UI (UGUI and UI Toolkit) has a new design and adapts to the device: anchored to the bottom on phones and centered on tablets, the same size across screen densities, inside the safe area, with at most three options and the webshop first, and it closes when the player taps outside it.
- Payment Providers - The payment option picker no longer offers a Payment Provider or the webshop for a subscription, as subscriptions are not supported yet for Payment Providers. The platform store option is still shown, and `ValidatePurchaseOption` returns `false` for an option list that routes a subscription to a Payment Provider.
- Payment Providers - `IPaymentProvidersExtendedPurchaseService.SetCustomMetadata` now throws an `ArgumentException` for metadata the Payment Provider backend doesn't accept: more than 20 entries, a key longer than 40 bytes or a value longer than 100 bytes in UTF-8, or a key or value containing a NUL character. The message names the rule that was broken, and the metadata set before is kept.

### Fixed
- Apple - Fixed the legacy `IAppleConfiguration.SetEntitlementsRevokedListener`, which threw an `InvalidCastException` on every revoked entitlement instead of calling the listener. The listener is now called with the revoked product. (Since Unity IAP 5.0.0)
- Apple (StoreKit 2) - Fixed `CheckEntitlement` returning `EntitledUntilConsumed` for an already confirmed consumable when `SKIncludeConsumableInAppPurchaseHistory` was enabled. It now returns `NotEntitled` once the purchase is confirmed.
- Fake Store - In projects that use only the Input System package (1.1.1 or later), the EventSystem that the dialog and the UGUI Purchase Options UI create when the scene has none now responds to input.
- Google Play - A failed store connection now reports Google's billing response code and debug message in `StoreConnectionFailureDescription.message`.
- Payment Providers - In the Purchase Options UI (UGUI and UI Toolkit), disposing the provider while `ShowPurchaseOption(string)` is waiting for payment provider eligibility, for example on a scene change, now returns `null` instead of throwing a `NullReferenceException`.
- Payment Providers - In the Purchase Options UI (UGUI and UI Toolkit), the text of an "AppleAppStore" or "GooglePlay" option passed to `ShowPurchaseOption(IReadOnlyList<PurchaseOption>)` is now readable. It was drawn in the theme's text color on the button's own black or white background.
- Payment Providers - In the UI Toolkit Purchase Options UI, an option's label no longer runs underneath its badge, and the title no longer runs into the close button at narrow widths.
- Payment Providers - On Unity 6000.3 and later, the Google Play option in the Purchase Options UI's dark theme could show color bands instead of the Google Play logo. The package no longer includes the unused SVG copies of the logo that caused it.
- Payment Providers - The Payment Provider store now supports [disabled domain reload](https://docs.unity3d.com/2023.2/Documentation/Manual/DomainReloading.html) in the Editor. Previously, a store from an earlier Play session with an unresolved order could check that order again when the Editor regained focus.

## [5.5.1] - 2026-11-13
### Changed
- Updated the `com.unity.services.core` dependency to 1.19.0, which fixes "Attempted to get location for assembly Unity.Services.Core.Editor ... while it is unloading" being logged on every domain reload under CoreCLR.
- Authoring - Deploying a routing config (`.iaprouting`) now reads the routing on the server first and names the tags that the deploy removes because the file doesn't have them, also on a dry run. A failed read now fails the deploy instead of overwriting routing that was never read. The `enforceProviderTagValidation` field is no longer sent, as the server never used it; files that still have it load as before.
- Samples - Updated the samples to use `PurchasingController` instead of `StoreController` and the individual store, product and purchase services.

### Fixed
- Authoring - Fixed a `403 Forbidden` error logged on every domain reload since 5.5.0 when ProjectSettings has a cloud project ID that isn't linked, or that the signed-in user can't access. Comparing catalog items against their remote counterpart is now skipped when the project isn't linked or has no catalog items. If the project's environments can't be loaded, the reason now shows as the items' status in the Deployment window instead of as a Console error.
- Authoring - A pending wait for the project to be linked to a cloud project no longer keeps the catalog deployment objects alive across a code reload, which leaked under CoreCLR.
- Google Play - `UpgradeDowngradeSubscription(Product, Product, GooglePlayReplacementMode)` no longer fails with "Sequence contains no matching element" when the old subscription isn't among the fetched purchases. It now falls back to the old product's transaction id.
- Insights - Purchase and session events now include the Firebase session ID when one is available and allowed. It was collected when consented to, but left out of the event sent to Unity, so it never reached Unity's purchase data.
- Remote catalog - Products could be missing from the remote catalog and from Payment Provider products when the environment holds more than 100 configs, because fetching stopped at the first page with fewer than 100 items. Fetching now continues until the server reports no more items.

## [5.5.0] - 2026-11-04
### Added
- Added `Order.StoreName` and `Product.StoreName`, the name of the store an order belongs to or a product was fetched from.
- Added `PurchasingController`, which drives several stores (for example Google Play and a Payment Provider) from one object. Calls apply to every store unless a `storeName` is passed, and calls that take a `Product` or `Order` go to its `StoreName`.
- Added `IOrderInfo.PurchaseDate`, the UTC date and time of the purchase. It is `null` when the store does not provide one, for a `DeferredOrder`, and for a `FailedOrder` that was not a pending order first.
- Apple - Added `IAppleStoreExtendedService.ClearTransactionLog(bool debugOnly)`, which can also clear the transaction log in release builds. `ClearTransactionLog()` is now obsolete.
- Apple - Added the `IAP_DISABLE_IDFA` scripting define symbol for apps in the Kids Category. When set, iOS and tvOS builds leave out the AdSupport framework and the code that reads the advertising identifier (IDFA). Developers remain responsible for their own child-directed designation and for any other SDKs in their app.
- Authoring - Catalog items have an optional purchase limit (count per hour, day or month) in the inspector and as the `PurchaseLimitCount` and `PurchaseLimitPeriod` `.catalog.csv` columns. Catalog items are now deployed with the `UnityRemoteCatalog` 1.2.0 schema.
- Payment Providers - Added `IPaymentProvidersExtendedService.GetPurchaseEligibility`, which returns whether the player can buy each catalog listing now, how many purchases remain, and when the limit resets.
- Payment Providers - Added `PaymentProviderProductMetadata.purchaseLimit`, which exposes a catalog listing's purchase limit (`count` per `PurchaseLimitPeriod` of `Hour`, `Day` or `Month`). It is null when the listing has no limit.
- Payment Providers - Added `PurchaseFailureReason.PurchaseLimitReached`. A purchase that would exceed the catalog listing's purchase limit now fails with this reason instead of `ExistingPurchasePending` or `DuplicateTransaction`.
- Payment Providers - Added `StoreController.PaymentProvidersExtendedService`, named like the other extended services. Update calls to `StoreController.PaymentProviderStoreExtendedService` to use the new name; the old name will be removed in a future major version.

### Changed
- Apple - Updated the Apple privacy manifest ([PrivacyInfo.xcprivacy](https://docs.unity.com/en-us/iap/privacy-and-consent/apple-privacy-manifest#privacyinfo.xcprivacy)) with the data the SDK collects.
- Authoring - Comparing catalog items against their remote counterpart now only reports differences. A matching item no longer shows "Up to date", which could become stale when the remote changed afterwards; an item showing "Deployed" keeps that status unless a difference is found.
- Editor - Redesigned the In-App Purchasing settings page, with "Cloud setup" and "AI Skills" tabs and cards for each store and payment provider.

### Fixed
- A `PendingOrder` that arrives while `OnPurchasePending` has no subscriber is no longer treated as handled. The next `FetchPurchases` after subscribing sends it to `OnPurchasePending`. Previously it was not sent there again until the next launch.
- AI skill - The skill now points to the [Platform compliance](https://docs.unity.com/en-us/iap/platform-compliance) guidance.
- Apple (StoreKit 2) - `ConfirmPurchase` now reports a `FailedOrder` through `OnPurchaseConfirmed` when StoreKit cannot finish the transaction (for example, while offline), after trying three times. That transaction now stays pending and is redelivered on launch matching the behavior of the other stores.
- Apple (StoreKit 2) - Fixed pending transactions that could not be finished. Confirming a `PendingOrder` now finishes its transaction even when StoreKit no longer lists it as unfinished.
- Apple - Clearing the transaction log no longer throws a `DirectoryNotFoundException` when nothing has been recorded yet or the log was already cleared.
- Apple - The App Receipt in `order.Info.Receipt` is now always up to date.
  - `IAppleStoreExtendedPurchaseService.SetRefreshAppReceipt` is `true` by default again.
- Apple - The store now starts listening for transactions only once products are fetched and `OnPurchasePending` has a subscriber. Purchases left unfinished from an earlier session are now delivered to `OnPurchasePending` when the game subscribes, instead of being delivered to no one right after `FetchProducts`. On StoreKit 1, `RestoreTransactions` called before that now fails right away with a message, instead of never completing.
- Editor - Fixed an `AssemblyLoadContext` leaking on every code reload under CoreCLR.
- Editor - Without a domain reload, a Play session no longer reuses the Payment Provider, webshop, live content and catalog clients of an earlier session, which kept that session's access token, environment and project. Session events are sent again in every Play session, not only the first.
- Editor - Without a domain reload, Developer Data settings changed in the Unity Dashboard are now picked up in the next Play session.
- Fixed Nintendo Switch 2 player builds failing when the In-App Purchasing package is installed.
- Google Play - A consumable that was already consumed is no longer reported through `OnPurchasePending` again when a device with a stale Play cache returns it after the app restarts. Previously it came back on every launch and could never be confirmed.
- Payment Providers - On iPad, a purchase made in the external browser is no longer cancelled when the browser opens in a window overlapping the game. The game briefly regained focus, which cancelled the order while the player was still paying.
- Payment Providers - The Purchase Options UI keeps its rounded backgrounds, button colours and payment brand logos when entering Play Mode again without a domain reload. Previously, every Play session after the first drew flat rectangles and generic options until the next domain reload.
- Remote catalog - Calling `RemoteCatalogProvider.FetchRemoteCatalog` again no longer duplicates every product; it replaces the previous catalog, and leaves it empty if the fetch fails.
- Xbox - macOS and Linux player builds no longer fail with `XGamingRuntime` compile errors when "Build for Microsoft GDK" is enabled.

## [5.4.4] - 2026-10-02
### Added
- Added a dependency on `com.unity.services.deployment`, so the Deployment window is available for deploying catalog items without installing it separately.
- Authoring - Newly created `.ucat` files include a `$schema` reference for editor and CLI validation.
- Editor - Added a button to migrate a codeless product catalog to the Remote Catalog, on the In-App Purchasing settings page and in the IAP Catalog window.
- GooglePlay - Android builds now log a warning when no Google Play license key is set in the cloud project settings, or when the project isn't linked to a cloud project.
- Payment Providers - Added `ProductDescription.catalogListingId` and a `ProductDescription(string, ProductMetadata, string)` constructor that sets it, so a store whose catalog listings share a store-specific id can describe each listing with its own metadata.

### Changed
- Authoring - `.catalog.csv` columns are now derived from the catalog item model itself, so a property added to a catalog item appears in CSV without a parsing change, and the Editor and the UGS CLI pick the columns up from the same place. Column order, cell formatting and the warnings reported for a malformed file are unchanged.
- Editor - Codeless In-App Purchasing is closed to new projects. *Services > In-App Purchasing > Create IAP Button*, *Create IAP Listener* and *IAP Catalog* are available only in a project that already has a legacy catalog, and the "IAP Catalog..." button has been removed from the IAP Button inspector. Existing `CodelessIAPButton` and `IAPListener` components keep working, and a project using codeless keeps its menu items.
- Editor - The In-App Purchasing settings page presents the local catalog as a legacy one. The section is titled "Legacy Catalog", it appears only when the project has an existing legacy catalog to migrate, and its button reads "Migrate to Remote Catalog" rather than opening the catalog editor.
- Editor - Android store stripping now runs once per player build through a build callback, rather than once per scene through `[PostProcessScene]`. It no longer runs on entering Play Mode.

### Fixed
- A `FailedOrder` reported through `OnPurchaseConfirmed` now carries the `Info` (receipt, transaction ID) of the `PendingOrder` passed to `ConfirmPurchase`.
- Analytics - Apple (StoreKit 2) - Fixed transaction data reported to Unity Analytics for revenue validation.
- Apple - Fixed a main-actor violation under Swift 6 strict concurrency, where native entry points with no guaranteed thread performed reads that are only valid on the main thread.
- Apple (StoreKit 2) - Fixed the introductory offer data. It is now properly returned in `GetProductDetails` and `GetIntroductoryPriceDictionary`. Both now also include an `isEligibleForIntroOffer` field indicating whether the user can redeem the offer.
- Apple - `GetProductDetails` and `GetIntroductoryPriceDictionary` now keep products from every fetch instead of only the most recent one. Previously, fetching additional products replaced the previously fetched ones in these dictionaries.
  - These products are now cleared before the `OnAuthAccountChanged` event is raised, and only when that event has a subscriber; a product fetch in flight at that moment is failed instead of caching the previous account's results.
- Apple - `bool` values returned from native code are now marshalled as a single byte, matching Objective-C `BOOL` and Swift `Bool`. The default marshalling reads four bytes, so the three unused bytes could make a native `false` surface as `true` in `IAppleExtensions.canMakePayments`.
- Apple (StoreKit 2) - Fixed intermittent multi-minute delays in product fetches, purchases, and other StoreKit operations while the app was under load, most noticeable on older devices.
- Apple - Callbacks passed to native code are now kept alive for the lifetime of the process. The previous code relied on garbage collector behaviour that does not hold under CoreCLR, which is available as an experimental build option in 6000.7. Projects using the default Mono scripting backend are unaffected.
- Apple - Google Analytics identifiers are collected for iOS and tvOS when Google Analytics is linked, or when Developer Data Collection is set to Recommended, in addition to the existing end-user ads consent requirement. Configure this in the Unity Dashboard, under Project Settings > Developer Data.
- Apple (StoreKit 2) - Fixed a purchase being reported twice when `Transaction.updates` delivered it separately from its `purchase()` call's answer. If the updates delivery came first and the purchase was confirmed before the answer arrived, the answer failed with a spurious `PurchaseFailureReason.DuplicateTransaction`; otherwise `OnPurchasePending` fired a second time. Each purchase is now reported once, whichever copy arrives first; other transactions delivered during a purchase, such as a subscription renewal, are still reported immediately.
- Authoring - A `.catalog.csv` cell that can't be read is now reported once per row rather than once per read, and a numeric `ProductType`, `Language` or `PromotionType` cell outside the values those types define is reported instead of being stored as a value with no name.
- Authoring - Fixed an exception when leaving a catalog item inspector with unsaved changes.
- GooglePlay - Fixed an `ArgumentNullException` when Google Play reports a purchase update with no purchase in flight (e.g. when a cancelled subscription's active period expires) and no product id is known; the failure is now reported with an `UnknownProduct` placeholder product.
- Payment Providers - The country, currency and locale sent when creating checkout and webshop sessions are now read from the device's OS settings (natively on Windows, macOS, Android, iOS, tvOS and visionOS) instead of .NET `System.Globalization`, which reported `en-US`/`US`/`USD` for many locales regardless of the OS region. Store-provided storefront data still takes precedence when available.
- Payment Providers - On iOS, fetching the App Store storefront via `ExternalPurchaseClient.FetchStorefrontAsync` now also applies the storefront country, and on iOS 17 and later its currency, to subsequent Payment Provider orders. The currency also needs Xcode 16.3 or newer at build time, and is omitted on older toolchains.
- Payment Providers - For products with multiple `Product.catalogListings` entries, each catalog listing now shows its own metadata and price, matching what checkout charges.
  - Purchase Options UI - Discount badges and the webshop option now use the selected catalog listing.
  - Orders returned after checkout and from `FetchPurchases` now report the catalog listing that was bought, instead of the product's base listing.
- Payment Providers - Catalog listing titles and descriptions now fall back to an entry matching the player's language (e.g. `en-NG` → `en-US`) before defaulting to the first available entry.

## [5.4.3] - 2026-09-03
### Added
- Authoring - Payment Provider Routing files (`.iaprouting`) can now be created and deployed from the Unity Editor Deployment Window.
- Authoring - Added validation preventing deployment of catalog items whose store-specific product ID overrides conflict across different SKUs. Per-item validation also catches empty override values and duplicate store entries.
- Google Analytics identifiers are collected when Google Analytics is linked, or when Developer Data Collection is set to Recommended, in addition to the existing end-user ads consent requirement. Configure this in the Unity Dashboard, under Project Settings > Developer Data.
- GooglePlay - Added `IGoogleOrderInfo.OrderId` (accessible via `Order.Info.Google.OrderId`), exposing the Google Play order id of a purchase ([`Purchase.getOrderId()`](https://developer.android.com/reference/com/android/billingclient/api/Purchase#getOrderId())).
- GooglePlay - Added `IGoogleOrderInfo.PurchaseToken`, exposing the Google Play purchase token under its own name. This returns the same value as `IOrderInfo.TransactionID`, which contains the purchase token on Google Play.
- Authoring - When catalog items (`.ucat` or `catalog.csv`) are changed, they will now be compared to their remote counterpart if it exists. 

### Changed
- Insights - On Unity 6000.7.0a7 and newer, the package uses the Editor's built-in Insights module to report IAP telemetry. Activating the module also collects data classed as essential to its operation, including session and app lifecycle events, device and OS attributes, and identifiers that associate telemetry with a project and session. Collection is governed by Unity's [Developer Data framework](https://docs.unity.com/cloud/en-us/developer-data-framework/overview) and can be managed per project in the Diagnostics section of Project Settings. On older Editor versions, the package reports through the existing gateway, unchanged.
- Authoring - `.ucat` catalog files now serialize store ID overrides as flat fields (`googleOverride`, `appleOverride`, `xboxStoreOverride`, `macAppStoreOverride`) instead of the `storeIdOverrides` array. Existing files with the array format are still read correctly.
- Remote Catalog - Runtime catalog requests now use the project-scoped Live Content domain.
- Updated the link to the Apple Developer Program License Agreement in [Third Party Notices](./Third%20Party%20Notices.md).

### Fixed
- Catalog - `CatalogProvider` no longer applies another store's product ID override to stores that have none. Products with an override for only some stores (e.g. Apple but not Google) now correctly fall back to the default product ID on the other stores.
- Catalog - The legacy `UnityPurchasing.Initialize` path now resolves the running store before fetching products. Previously it used whichever store-specific product ID was registered last, so a product configured with `ConfigurationBuilder.AddProduct` for more than one store could be fetched using another store's ID. Products with an override for a single store were unaffected.
- GooglePlay - Fixed OrderInfo.Receipt's price_amount_micros returning a string instead of a long.
- GooglePlay - Confirming a `PendingOrder` that Google Play has already acknowledged now triggers `OnPurchaseConfirmed` with a `PurchaseFailureReason.DuplicateTransaction` `FailedOrder`. Previously `OnPurchaseConfirmed` was not triggered at all. This applies to `ProductType.NonConsumable`, `ProductType.Subscription` and `ProductType.Unknown` products, and can happen when the purchase was acknowledged by your backend or on another device.
- GooglePlay - `FetchPurchases` and `RestoreTransactions` silently dropped purchases whose products had never been fetched; these are now returned as unknown products.
- GooglePlay - Fixed Android builds failing with `Execution failed for task ':launcher:checkReleaseDuplicateClasses'` on specific Unity Editor versions.
- GooglePlay - Fixed `AndroidJavaObject` references causing a memory leak when fetching products.
- Editor Play Mode - Fixed slow Play Mode entry on projects with many assets by skipping Android store configuration outside of player builds.
- Apple - Fixed additional Swift 6 strict concurrency data race errors in `TransactionObserverUseCase`, `TransactionUseCase`, and `UnityPurchasingInAppBrowserController` that caused build failures when `SWIFT_STRICT_CONCURRENCY` is set to `complete`.
- Apple - Purchasing now uses the product cached at fetch time instead of re-fetching it from the App Store on every purchase call.
- Apple - Product lookup errors at purchase time (e.g. network failures) are now reported with their real error message instead of being misreported as `PurchaseFailureReason.ProductUnavailable`.
- Apple - `FailedOrder`s with `PurchaseFailureReason.DuplicateTransaction` reported through `OnPurchaseFailed` now carry the order's `Info` (including `TransactionID`) instead of an empty `OrderInfo`, so the failure can be attributed to the transaction it concerns.
- Apple - `OnPurchaseFailed` with `PurchaseFailureReason.DuplicateTransaction` is no longer raised for transactions redelivered by the store; it now only follows a `Purchase` call. StoreKit 1 keeps its previous behaviour.

## [5.4.2] - 2026-07-24
### Added
- Payment Providers - `IPaymentProvidersExtendedPurchaseService.SetCustomReferenceId(string?)` — sets the `CustomReferenceId` sent on new Payment Provider orders, echoed back on the order and its webhooks so you can reconcile IAP orders with your own internal system.
- Payment Providers - `IPaymentProvidersExtendedPurchaseService.SetCustomMetadata(IReadOnlyDictionary<string, string>?)` — sets an arbitrary `string` key/value dictionary sent as `Metadata` on new Payment Provider orders.
- Payment Providers - `IPaymentProvidersOrderInfo` — Payment-Provider-specific order details accessible via `order.Info.PaymentProviders`. Exposes `CustomReferenceId` (the value set via `SetCustomReferenceId`) and `Metadata` (the value set via `SetCustomMetadata`).
- Authoring - Deploy auto-creates any webshop categories referenced by catalog items but missing from the categories document. Existing categories are left untouched.

### Changed
- Package description - Corrected the setup instructions to point to `Services > In-App Purchasing > Configure`, replacing the outdated `Window > General > Services` path.
- Purchasing - Purchases with a store specific id not found in the current catalog will attempt to find the matching uSku in the Remote Catalog
- Purchase Options UI - Replace "Google Pay" and "Apple Pay" assets with appropriate "Google Play" and "In-App Purchase" assets.

### Fixed
- GooglePlay - A failed purchases query (non-OK billing result) was indistinguishable from a user owning no purchases, so a lapsed subscription could not be reliably detected.
   - `FetchPurchases` now invokes `OnPurchasesFetchFailed` on failure with the billing response code instead of `OnPurchasesFetched` with an empty list.
   - `CheckEntitlement` now reports `EntitlementStatus.Unknown` on failure instead of `EntitlementStatus.NotEntitled` when the purchases query fails.
- Apple (StoreKit 2) - `FetchPurchases` no longer reports expired subscriptions as pending purchases via `OnPurchasePending`.
- Apple (StoreKit 2) - Purchase failures were reported with the wrong `PurchaseFailureReason`. `Unknown` errors were surfaced as either `ValidationFailure` or `SignatureInvalid`.
- Apple (StoreKit 2) - Purchase failures that have a specific `PurchaseFailureReason` are now more accurately reported instead of being `Unknown`.
- Apple (StoreKit 2) -  confirm success (`OnPurchaseConfirmed`) is now reported only after the native `Transaction.finish` call has completed, instead of unconditionally before it ran. A finish that does not find a matching unfinished transaction now reports a `DuplicateTransaction` confirm failure, as the transaction has likely already been finished.
- Apple - Added missing `tvOS 18.1` availability check, causing `'ExternalPurchaseCustomLink' is only available in tvOS 18.1 or newer` build failure.
- Removed obsolete `Lumin` and `Stadia` platform entries from assembly definitions, silencing unknown-platform warnings in recent Unity editors.

## [5.4.1] - 2026-07-07
### Changed
- Updated AI skill with D2C and migration patterns.

### Fixed
- Apple - Resolved compiler error when building for macOS.
- Catalog Editor - Changed visibility on some generated classes from public to internal.

## [5.4.0] - 2026-06-29
### Added
- [Direct to Consumer (D2C) payment providers](https://docs.unity.com/en-us/iap/payment-providers) - Integrate D2C payment providers with Unity In-App Purchasing to sell and fulfill products through off-platform transactions.
- [Unity Webshops](https://docs.unity.com/iap/webshop) - Launch a branded web storefront for your In-App Purchasing catalog from the Unity Dashboard, with theming, hosting, and payments handled for you.
- [Remote Catalog](https://docs.unity.com/en-us/iap/payment-providers/configure-remote-catalog) - Define your product catalog and upload it to the Remote Catalog service.
- [Purchase Options UI](https://docs.unity.com/en-us/iap/payment-providers/initiate-purchase) - Start a purchase from your application and let players choose how to pay with the Purchase Options UI.
- These new features listed above all require `com.unity.services.authentication` 3.7.1 and above.
- [Catalog Listings](https://docs.unity.com/en-us/iap/payment-providers/configure-remote-catalog#products-and-catalog-listings) - A single product can now expose multiple purchasable offers via `CatalogListing`. Catalog Listings are defined in the Remote Catalog.
   - All functions previously using a `Product` now have a new overload using `CatalogListing`
   - All functions previously using a productId now use a catalogListingId
   - Entitlement checks now query every `CatalogListing` on a product and report the highest `EntitlementStatus`, so multi-listing products (for example, `no_ads` and `no_ads_discounted`) resolve correctly regardless of which listing the player originally purchased.
   - Products without a catalog listing are backward compatible - a default catalog listing will be created where the `catalogListingId` matches the Product's uSku.
- [Compliance with Apple and Google external purchase requirements](https://docs.unity.com/en-us/iap/payment-providers/external-purchase-compliance) - Comply with Apple and Google's requirements for external purchases.

### Changed
- GooglePlay - Billing Library updated to 9.0.0 (was 8.3.0).
- Updated `com.unity.services.core` dependency to 1.18.0.
- The minimum Unity Editor version supported is 2022.3.
- Authentication - The IAP SDK will clear products and purchases before raising the `OnAuthAccountChanged` event to prevent stale prices/listings/orders. From this callback, re-run your initialization flow for the new account: `FetchCatalog` → `FetchProducts` → `FetchPurchases`. Cached purchases and products will only be cleared on Authentication sign-in events when StoreController.OnAuthAccountChanged has at least one listener set.

### Fixed
- Fixed compile errors caused by naming collisions when a project imports a third-party package that exposes a top-level `UnityUtil` namespace.

### API changes
#### Payment Providers
- New `PaymentProvidersExtendedPurchaseService` exposed on `StoreController`; new `PaymentProviders` property on `PurchaseService` / `IPurchaseService`.
- `IPaymentProvidersExtendedPurchaseService.SetPaymentProviderOverride(string)` — overrides which payment provider is used in purchases.
- `IPaymentProvidersExtendedService.GetEligiblePaymentProviders()` — returns providers in priority order; empty list means none eligible.
- `IPaymentProvidersExtendedPurchaseService.SetComplianceCheck(Func<PaymentProviderComplianceContext, Task<bool>>)` — gates Payment Provider purchases on your compliance rules; returning `false` fails the purchase with `PurchasingUnavailable`.
- `IPaymentProvidersExtendedPurchaseService.GenerateURL(string sku, IReadOnlyList<PaymentProviderToken>?)` — fetches the redirect URL up front (e.g. for compliance display) without opening it.
- `IPaymentProvidersExtendedPurchaseService.Purchase(ICart, string)` and `PurchaseProduct(string catalogListingId, string)` — route a single purchase through a specific provider without mutating the value set by `SetPaymentProviderOverride`.
- `IPaymentProvidersExtendedPurchaseService.RedirectToWebshop(string? catalogListingId = null, IReadOnlyList<PaymentProviderToken>? externalTokens = null)` — opens the Unity webshop for a catalog listing, running the registered compliance callback first. When no catalog listing id is specified, redirects to the webshop's frontpage.
- In-app webview support for checkout URLs:
  - New `CheckoutPresentationMode` enum (`ExternalBrowser` default, `WebView`).
  - `IPaymentProvidersExtendedService.SetWebshopPresentationMode(CheckoutPresentationMode)`
  - `IPaymentProvidersExtendedService.SetCheckoutPresentationMode(CheckoutPresentationMode)`
  - `IPaymentProvidersExtendedService.SetWebViewLauncher(IWebViewLauncher?)` — plug in a custom webview implementation.
  - `IPaymentProvidersExtendedService.SetDeepLinkScheme(string?)` — Configure a deep-link URL scheme that the IAP SDK will listen for while a webview checkout is open.
  - Built-in launchers on iOS (SFSafariViewController) and Android (Chrome Custom Tabs); Standalone/Editor/WebGL fall back to the external browser.
- `PaymentProviderProductMetadata` — exposes `hasWebshop`, `localizedWebshopPrice`, `webshopPriceString`. Retrieve via `productMetadata.GetPaymentProviderProductMetadata()`.

#### Purchase Options UI
- New public API: `IPaymentOptionProvider`, `PurchaseOption`.
- Obtained via `IPaymentProvidersExtendedService.GetPaymentOptionProviderUGUI()` or `GetPaymentOptionProviderUITK(UIDocument?)` (pass an explicit `UIDocument` in scenes with multiple documents; default auto-discovers the first one).
  - UI Toolkit implementation requires `com.unity.modules.uielements`, gated on a new `IAP_UIELEMENTS` versionDefine; the UGUI implementation and the interface compile without that module.
- Entry points: `ShowPurchaseOption(catalogListingId)` (native and top eligible provider for a single listing) and `ShowPurchaseOption(IReadOnlyList<PurchaseOption>)` (cross-product picker). A webshop button is appended to the single-listing form when `PaymentProviderProductMetadata.hasWebshop` is true.

#### Catalog Listings
- Added support for `CatalogListing` — a single product can expose multiple purchasable offers, and all purchase flows target the specific listing requested. Existing products remain fully backward compatible with a single catalog listing whose `catalogListingId` equals `uSku`.
- New public API:
  - `CatalogListing`
  - `Product.uSku` (returns what `Product.definition.id` used to return)
  - `Product.type` (returns what `Product.definition.type` used to return)
  - `Product.catalogListings`
  - `ProductDefinition.catalogListingId`
  - `ProductDefinition(string id, string storeSpecificId, ProductType type, string catalogListingId, bool enabled = true, IEnumerable<PayoutDefinition>? payouts = null)`
  - `CartItem.CatalogListingId`
  - `CartItem(Product, string catalogListingId, int quantity = 1)`
  - `CartItem(Product, CatalogListing, int quantity = 1)`
  - `IReadOnlyProductCache.FindByCatalogListingId(string?)`
  - `IReadOnlyProductCache.FindByStoreSpecificId(string?)`
  - `IProductService.GetProductByCatalogListingId(string catalogListingId)`
  - `IPurchaseService.PurchaseProduct(string catalogListingId)`
  - `IAppleStoreExtendedProductService.FetchStorePromotionVisibility(string catalogListingId, …)`
  - `IAppleStoreExtendedProductService.SetStorePromotionVisibility(string catalogListingId, AppleStorePromotionVisibility)`
  - `IAppleStoreExtendedProductService.SetStorePromotionOrder(List<string> catalogListingIds)`
  - `IGooglePlayStoreExtendedPurchaseService.UpgradeDowngradeSubscription(Order, string newCatalogListingId, GooglePlayReplacementMode)`

#### Compliance
- Apple - Added `ExternalPurchaseClient` to support [external purchase custom links](https://developer.apple.com/documentation/storekit/externalpurchasecustomlink).
- GooglePlay - `ExternalBillingProgramClient` now also supports [external offers](https://developer.android.com/google/play/billing/external).

#### Authentication
- Authentication - `IStoreService.OnAuthAccountChanged` triggered when the end-user account switches mid-session.

## [5.3.1] - 2026-05-27
### Added
- Xbox - Added purchase verification support through the Microsoft Store Collections service. See [In-app purchases for Xbox games](https://docs.unity3d.com/6000.4/Documentation/Manual/xbox-games-on-windows-iap.html) for more details.

### Fixed
- Fixed compile errors caused by naming collisions when a project imports a third-party package that exposes a top-level `UnityUtil` namespace.
- Google - Fixed a race condition where purchases could be silently lost when `FetchPurchases` completed before `FetchProducts` populated the product details cache. Missing product details are now pre-fetched before purchases are built.
- Google - Fixed a `NullReferenceException` when constructing a `GooglePurchase` for an owned purchase whose `AccountIdentifiers` are null (test purchases or apps that don't call `SetObfuscatedAccountId`).
- Google - Fixed a `NullReferenceException` in `ProductDetailsConverter.BuildProductDescription` when a product has no subscription offer details (returned as null by Google Play for non-subscription products).
- Google - Fixed a `NullReferenceException` where `Purchase` references received from `QueryPurchasesAsync` could become invalid across an async boundary. The references are now cloned to long-lived global JNI references inside the billing-client callback.

## [5.3.0] - 2026-05-04
### Added
- Added support for [disabled domain reload](https://docs.unity3d.com/2023.2/Documentation/Manual/DomainReloading.html) in the Editor.
- Xbox - Added integration with Xbox Store for Xbox Series, Xbox One, and Windows. Get started with [Unity GDK integration](https://learn.microsoft.com/en-us/gaming/gdk/docs/gdk-dev/pc-dev/tutorials/get-started-with-unity-pc/gdk-unity-end-to-end-guide?view=gdk-2510).
- Project Settings allow you to access IAP AI skill with migration capabilities from v4 to v5

### Fixed
- Apple - Fixed Swift 6 strict concurrency warnings that caused build failures when `SWIFT_STRICT_CONCURRENCY` is set to `complete`.
- Apple - Fixed `RestorePurchases`/`FetchPurchases` callback never firing on StoreKit 1 when the user has no purchase history.
- Apple - Fixed visionOS incorrectly defaulting to StoreKit 1 instead of StoreKit 2.
  - To continue using the previous behaviour, set `StoreKitSelector.forceStoreKit1` to `true` on visionOS.
- Fixed `IndexOutOfRangeException` happening in the catalog editor when exporting with an empty catalog item.

## [5.2.1] - 2026-03-27
### Fixed
- Apple - Fixed an issue where `OnPurchaseFailed` would not trigger when re-purchasing non-consumables.
- Apple - Fixed tvOS build failure caused by missing `tvOS 15.0` availability on the `SKPaymentTransactionObserver` extension in `PurchaseUseCase.swift`.
- Apple - Fixed `GetProductDetails` returning an empty dictionary.
- Google - Fixed an issue where `OnPurchasesFetchFailed` could be triggered when foregrounding the application while the store connection wasn't established.
- Updated description of `OnPurchaseDeferred` in `IPurchaseService` and `StoreController`.

## [5.2.0] - 2026-02-23
### Added
- Added `OnStoreConnected` callback to complement the existing `OnStoreDisconnected` callback, to provide symmetrical connection state handling.

### Fixed
- Apple - Fixed `StorefrontResponse` not being found on VisionOS.
- Apple -`IPurchaseService.ProcessPendingOrdersOnPurchasesFetched` applies to `AppleAppStore` and `MacAppStore`.
  - This resolves a issue on iOS 26.2+, where `OnPurchasePending` was not invoked for existing pending orders during startup.
  - Setting `IPurchaseService.ProcessPendingOrdersOnPurchasesFetched` to `false` on Apple platforms may result in missing `OnPurchasePending` events for iOS versions 26.2+.
- Apple - Fixed `InvalidPublicKeyException` exception being thrown when creating a `CrossPlatformValidator`.
  - If you experienced this issue, regenerate your `AppleTangle.cs` via Services > In-app Purchasing > Configure, and selecting `Obfuscate Apple License Key`. 
- Google - Fixed purchases made while the application is backgrounded not invoking the `OnPurchasePending` when foregrounding the application.
- Fixed `DuplicatedTransaction` happening on first time purchasing Consumables/Non-Consumables.

## [5.2.0-pre.2] - 2026-02-03
### Fixed
- GooglePlay - Fixed an exception that can occur when calling `ExternalBillingProgramClient.CreateBillingProgramReportingDetailsAsync`

## [5.2.0-pre.1] - 2026-01-26
### Added
- Apple - Added `FetchStorefront` API to retrieve the user's App Store storefront country code (StoreKit 2 only).
- GooglePlay - Added a new class, `ExternalBillingProgramClient`, to support [external content links](https://developer.android.com/google/play/billing/externalcontentlinks). This is a standalone class that supports external content links in the US and is not connected to Unity In-App Purchasing.

### Changed
- GooglePlay - Billing Library updated to 8.3.0 (was previously 8.0.0).
- Apple - Fixed visionOS `purchaseProductExceptionCallbacks` compilation issue.

## [5.1.2] - 2025-12-24
### Changed
- Added support for Unity 6.5+ build compatibility.

### Fixed
- Apple - Fixed `OnPurchaseFailed` invoked with `DuplicateTransaction` a few seconds after confirming a renewed subscription.
- Apple - Fixed macOS native bundle failing to load on macOS 11.x when using StoreKit 1.

## [5.1.1] - 2025-12-19
### Fixed
- Apple - Fixed SubscriptionInfo being lost when confirming a PendingOrder.

## [5.1.0] - 2025-12-12
### Added
- Custom Stores - Added a new constructor `CartItem(Product product, int quantity)` to support specifying the quantity of items in the cart.
- Custom Stores - Added `ReadOnlyProductCache` to `Store` to allow read only access to the internal product cache when implementing a custom store.
- Apple - StoreKit 1 support has been brought back for iOS, iPadOS, tvOS below 15.0 and macOS below 12.0.
  - By default, StoreKit 2 will be used, but older devices that are incompatible with it will use StoreKit 1.
  - Added `StoreKitSelector.forceStoreKit1` to force StoreKit 1 usage on all supported platforms.

### Changed
- `ProductDefinition` fields `id` and `storeSpecificId` fields are now non-nullable.
- `SubscriptionInfo` - `IsSubscribed()`, `IsExpired()`, `IsCancelled()`, `IsAutoRenewing()`, `GetRemainingTime()` are now calculated at call time.
- Apple - On buying an already confirmed product, a `FailedOrder` callback will be sent with the `DuplicateTransaction` reason.

### Fixed
- Apple - Fixed a missing import `StoreKit/StoreKit.h` when using `"UnityFramework/UnityFramework-Swift.h"`

## [5.0.4] - 2025-12-03
### Changed
- Apple - Improved SK2 transaction handling

## [5.0.2] - 2025-10-14
### Changed
- `IPurchaseService.RestoreTransactions` will now invoke `OnPurchasesFetched` for the restored purchases.

### Fixed
- Fixed `IProductService.OnProductsFetched` being invoked when 0 products were fetched.
- Fixed Minimal Coded IAP 5.0.0 Sample having a missing script reference.
- Removed a validation that prevented confirming a `PendingOrder` if there was an existing `ConfirmedOrder` for the same transactionID.
- Apple - Fixed a missing import `StoreKit/StoreKit.h` when using `<UnityFramework/UnityFramework-Swift.h>`
- Apple - `IPurchaseService.ProcessPendingOrdersOnPurchasesFetched` no longer applies to the Apple App Store since the store already returns pending orders on startup through the `IPurchaseService.OnPurchasePending` callback.
  - This fixes the case where you could obtain duplicate pending orders when `ProcessPendingOrdersOnPurchasesFetched` was set to `true`.
- Apple - Fixed an issue where FetchPurchases would be limited to a single order per product.
- Apple - Fixed an issue where a fetched subscription could appear as both a Pending and Confirmed Order.
- Apple - Removed usage of unsupported function `IAppleStoreExtendedPurchaseService.PresentCodeRedemptionSheet` in tvOS
- Apple - Fixed an issue where orders which were confirmed while offline would not invoke any callbacks on repurchase.
- Apple - Fixed a case where `GetPurchases()` would return duplicate pending orders.
- Apple - Fixed a case where `GetPurchases()` would return pending orders for orders that were already confirmed.
- Apple - Fixed the case where re-buying a subscription could consume it prematurely.
- Google - Fixed a case where a `ProductType.Consumable` product could be return in a `ConfirmedOrder` instead of a `PendingOrder` when the consumable was acknowledged, but not consumed.

## [5.0.1] - 2025-08-22
### Changed
- Updated `com.unity.services.core` dependency to 1.14.0

### Fixed
- Coded IAP backwards compatibility fixes:
  - `ProcessPurchase` will be invoked for restored purchases on their first encounter. This brings back the behaviour from IAP 4.13.0.
  - Apple - Fixed `Product.hasReceipt` and `Product.receipt` falsely returning a receipt for products that were not purchased.
- Apple - Fixed MacOS support for MacOS 12.0 and above. There was previously an issue for MacOS 12.0 to 13.5.1.

## [5.0.0] - 2025-08-07
### Added
- Samples - Added updated samples:
  - Added `01 Buying Consumables`
  - Added `02 Buying Subscriptions`
  - Added `03 Fetching Additional Products`
  - Added `04 Integrating Self-Provided Backend Receipt Validation`
  - Added `06 Initialize Unity Gaming Services`
  - Added `07 Catalog Provider`
  - Added `Apple App Store - 01 Refreshing App Receipts`
  - Added `Apple App Store - 02 Handling Deferred Purchases`
  - Added `Apple App Store - 03 Retrieving Product Receipt`
  - Added `Apple App Store - 04 Fraud Detection`
  - Added `Apple App Store - 05 Getting Introductory Subscription Prices`
  - Added `Google Play Store - 05 Fraud Detection`
  - Added `Google Play Store - 06 Local Receipt Validation`

### Fixed
- Apple - Purchase restoration fix - product ID field was incorrectly populated with transaction ID
- Google Play - Added handling for duplicate product IDs in store responses by skipping duplicates and logging warnings instead of failing with dictionary key error.
- Google Play - Fixed ProGuard minification issue preventing IAP from working in release builds

### Changed
- GooglePlay - Billing Library updated to 8.0.0 (was previously 7.1.1). No new feature support was added.
- Improved transaction fetching performance through parallel processing optimization

## [5.0.0-pre.8] - 2025-07-25
### Added
- Added `public CrossPlatformValidator(byte[] googlePublicKey, string googleBundleId)` constructor to `CrossPlatformValidator`.
- Added `GetProductById(string productId)` to `IProductService` and `StoreController`.
- Added `IPurchaseService.ProcessPendingOrdersOnPurchasesFetched` to control whether pending orders are processed when purchases are fetched. Defaults to `true`.

### Fixed
- Fixed a callback crash happening with StoreKit 2
- Fixed `IPurchaseService.ConfirmPurchase` failing with failure reason `ExistingPurchasePending`
- Fixed PendingOrders not being removed correctly from the IPurchaseService purchase cache when calling ConfirmPendingPurchase.
- Coded IAP backwards compatibility fixes:
  - `OnInitializedFailed` will only be invoked when all products failed to be fetched, rather than when any product fails to be fetched.
  - Purchases are now fetched on initialization (same behavior as in 4.x versions).
  - Fixed `OnInitialized` callback being triggered multiple times
- Apple - Fixed CheckEntitlement returning the wrong result when expired transactions are present.
- Apple - Apple receipt is properly updated when a purchase succeeds
- Apple - Improved performance of IPurchaseService.FetchPurchases()
- Apple - Fixed an issue where FetchPurchases would be limited to a single PendingOrder per product. All pending orders are now fetched properly.
- Apple - Fixed `IPurchaseService.CheckEntitlement` returning `EntitlementStatus.FullyEntitled` for unfinished subscriptions
- Apple - Fixed MacOS dynamic library not exposing functions.
- GooglePlay - Fixed a case where the `FetchPurchases` wouldn't invoke any callback when an internal exception occurred.

## [5.0.0-pre.7] - 2025-06-13
### Fixed
- Updated samples to use `OnOrderConfirmed(ConfirmedOrder order)` rather than `OnOrderConfirmed(Order order)`.

## [5.0.0-pre.6] - 2025-06-11
### Added
- Added `UnityIAPServies.StoreController` as a wrapper around the other services obtained through UnityIAPServices.
  - Added `StoreController.PurchaseProduct(string productId)` to initiate a purchase using only the productId.
- Added messages to `[Obsolete]` attributes on deprecated APIs, test methods, and internal classes.
- Samples - Added Minimal Coded IAP 5.0.0 Sample to demonstrate a very basic implementation of Coded IAP.
- Added documentation note in `UpgradeV5.md` clarifying the singleton behavior of `ConfigurationBuilder.Instance` and the use of its constructor as a workaround for scenarios requiring multiple initializations.
- Added backwards compatibility support for `IAPListener` and `CodelessIAPButton` callbacks. When updating from an older IAP version, your scripts will continue to work without modification.
- Apple - Added `IAppleStoreExtendedPurchaseService.SetRefreshAppReceipt` to refresh the receipt when a purchase succeeds (true by default). This is useful if are using a backwards compatible implementation or if you use `IOrderInfo.PurchasedProductInfo.subscriptionInfo`.
- Added `IOrderInfo.Google` to provide access to information specific to orders coming from the Google Play Store.
- Added `Orders.DeferredOrders` to provide access to deferred orders fetched from the store.
- Added back `useFakeStoreUIMode` and `useFakeStoreAlways` variables to `StandardPurchasingModule` for backwards compatibility.
  - Important: neither setting is respected by the FakeStore. Functionality has not been reimplemented.
- Added back `Instance(AppStore androidStore)` call to `StandardPurchasingModule` for backwards compatibility. Calling `Instance(AppStore androidStore)` will return the same results as `Instance()` regardless of the provided AppStore.

### Changed
- IAP Catalog - Renamed `Automatically initialize UnityPurchasing (recommended)` to `Automatically initialize UnityIAPServices (recommended)`.
  - Brought back `Apple Configuration`, `Google Configuration` and `Catalog Export` in IAP Catalog.
  - Updated translation locales for Google Play Store and Apple App Store
- Renamed APIs introduced since 5.0.0-pre.1 to improve consistency:
  - `IStoreService.ConnectAsync` to `IStoreService.Connect`
  - `IPurchaseService.ConfirmOrder` to `IPurchaseService.ConfirmPurchase`
  - `IPurchaseService.IsProductEntitled` to `IPurchaseService.CheckEntitlement`
  - `Entitlement.ProductChecked` to `Entitlement.Product`
  - `Entitlement.EntitlementOrder` to `Entitlement.Order`
  - `ConfirmOrderException` to `ConfirmPurchaseException`
  - `INativeStore.RetrieveProducts` to `INativeStore.FetchProducts`
- Callbacks introduced since 5.0.0-pre.1 were changed to events:
  - `IProductService.AddProductsUpdatedAction` and `IProductService.RemoveProductsUpdatedAction` were replaced with `IProductService.OnProductsUpdated`
  - `IProductService.AddProductsFetchFailedAction` and `IProductService.RemoveProductsFetchFailedAction` were replaced with `IProductService.OnProductsFetchFailed`
  - `IPurchaseService.AddPendingOrderUpdatedAction` and `IPurchaseService.RemovePendingOrderUpdatedAction` were replaced with `IPurchaseService.OnPurchasePending`
  - `IPurchaseService.AddConfirmedOrderUpdatedAction` and `IPurchaseService.RemoveConfirmedOrderUpdatedAction` were replaced with `IPurchaseService.OnPurchaseConfirmed`
  - `IPurchaseService.AddPurchaseFailedAction` and `IPurchaseService.RemovePurchaseFailedAction` were replaced with `IPurchaseService.OnPurchaseFailed`
  - `IPurchaseService.AddPurchaseDeferredAction` and `IPurchaseService.RemovePurchaseDeferredAction` were replaced with `IPurchaseService.OnPurchaseDeferred`
  - `IPurchaseService.AddFetchedPurchasesAction` and `IPurchaseService.RemoveFetchedPurchasesAction` were replaced with `IPurchaseService.OnPurchasesFetched`
  - `IPurchaseService.AddFetchPurchasesFailedAction` and `IPurchaseService.RemoveFetchPurchasesFailedAction` were replaced with `IPurchaseService.OnPurchasesFetchFailed`
  - `IPurchaseService.AddCheckEntitlementAction` and `IPurchaseService.RemoveCheckEntitlementAction` were replaced with `IPurchaseService.OnCheckEntitlement`
  - `IPurchaseService.RestoreTransactions` callback was moved from parameter to `IPurchaseService.OnRestoreTransactions`
  - `IStoreService.AddOnStoreDisconnectedAction` and `IStoreService.RemoveOnStoreDisconnectedAction` were replaced with `IStoreService.OnStoreDisconnected`
  - `IAppleStoreExtendedPurchaseService.AddEntitlementsRevokedAction` and `IAppleStoreExtendedPurchaseService.RemoveEntitlementsRevokedAction` were replaced with `IAppleStoreExtendedPurchaseService.OnEntitlementRevoked`
  - `IAppleStoreExtendedPurchaseService.SetPromotionalPurchaseInterceptorCallback` was replaced with `IAppleStoreExtendedPurchaseService.OnPromotionalPurchaseIntercepted`
  - `IGooglePlayStoreExtendedPurchaseService.SetDeferredProrationUpgradeDowngradeSubscriptionListener` was replaced with `IGooglePlayStoreExtendedPurchaseService.OnDeferredPaymentUntilRenewalDate`
  - `IStoreProductsCallback.OnProductsUpdated` was replaced with `IStoreProductsCallback.OnProductsFetched`
  - `IOnEntitlementRevokedUseCase.RevokedEntitlementAction` was replaced with `IOnEntitlementRevokedUseCase.OnEntitlementRevoked`
- Callbacks are now optional, but will output a warning in debug mode if not set.
  - `IPurchaseService.OnPurchasePending` is the only callback that should be present to handle a new purchase.
- Exceptions are no longer thrown, instead, the failure callback associated with the function will be invoked.
  - GooglePlay - The edge case where the Billing Client invokes the [onPurchasesUpdated](https://developer.android.com/reference/com/android/billingclient/api/PurchasesUpdatedListener#onPurchasesUpdated) with a `GoogleBillingResponseCode.Ok` and no purchase will now invoke the OnPurchaseFailed callback with `PurchaseFailureReason.PurchaseMissing` (previously `PurchaseFailureReason.Unknown`).
- Introduced a single callback for `CheckEntitlement` results via `OnCheckEntitlement`. The `Entitlement` model now carries status and optional error messages for consistent handling.
- GooglePlay- Added `IPurchaseService.Google.UpgradeDowngradeSubscription(Order, Product, GooglePlayReplacementMode)`. The other UpgradeDowngradeSubscription have been marked `[Obsolete]`.
- Unified purchase confirmation handling through a simplified Order hierarchy:
  - `FailedOrder` now inherits from `Order` base class for consistent error handling so all order types now share common base functionality
  - `IPurchaseService.OnPurchaseConfirmed` callback now returns `Order` type instead of `ConfirmedOrder`
  - `IPurchaseService.OnPurchaseFailed` is no longer invoked when `IPurchaseService.ConfirmPurchase` fails

### Removed
- `IGooglePlayStoreExtendedPurchaseService.SetDeferredPurchaseListener` was removed as it was unused. Instead use `IPurchaseService.OnPurchaseDeferred`.
- Exceptions introduced since 5.0.0-pre.1 that are no longer used have been removed:
  - `CheckEntitlementException`
  - `ConfirmPurchaseException`
  - `ProductFetchException`
  - `PurchaseFetchException`
  - `RestoreTransactionException`
  - `StoreConnectionException`
- Removed Amazon Appstore support, including related store implementations and references. Amazon store users should now implement their own custom store integration.

### Fixed
- Fixed an edge case where PendingOrder was not being returned when no ConfirmedOrder existed
- Apple - Fixed an issue where a crash could occur when closing the application while a StoreKit callback is being invoked.
- Apple - Fixed an issue where the receipt wasn't accurate (introduced by Unity IAP 5.0.0-pre.1)
- Google - Fixed an issue where ConfirmPurchase would throw an exception if there was no purchase to confirm. The `IPurchaseService.OnPurchaseConfirmed` callback will now be invoked with a clear error message.
- CancelButtonClicked in UIFakeStore returns `PurchaseFailureReason.UserCancelled` instead of `PurchasingUnavailable` when simulating a canceled purchase.
- Fixed `Entitlement.Order.Info` not returning the correct `OrderInfo`
- Fixed an issue where `IProduceService.FetchProducts` could remain in a blocked state and prevent fetching products

## [5.0.0-pre.5] - 2025-03-06
### Fixed
- Apple - Fixed an issue where transactions involving a consumable already purchased in the same session would result in them being finished without invoking the callback set with `IPurchaseServive.AddPendingOrderUpdatedAction`.
- Fixed an issue where some versions of the Unity Editor compiler were stripping `EmptyAnalyticsAdapter` when Analytics wasn't used.
- Implemented `jwsRepresentation` in `AppleOrderInfo` to support JWS representation handling. See [Apple StoreKit Documentation](https://developer.apple.com/documentation/storekit/verificationresult/jwsrepresentation-21vgo) for more details.
- Fixed namespaces causing this error: `Editor is a namespace but is used like a type`

## [5.0.0-pre.4] - 2025-02-04
### Changed
- GooglePlay - Billing Library updated to 7.1.1 (was previously 6.2.1). No new feature support was added.
- GooglePlay - `GooglePlayProrationMode` has been replaced with `GooglePlayReplacementMode` to match the Google Play Billing Library.
  - `GooglePlayReplacementMode.Deferred` has been changed from `4` to `6` to match the Google Play Billing Library. This change was also applied to `GooglePlayProrationMode.Deferred`.
  - `GooglePlayProrationMode` has been marked `[Obsolete]`
  - `GooglePlayProrationMode.UnknownSubscriptionUpgradeDowngradePolicy` has been replaced with `GooglePlayReplacementMode.UnknownReplacementMode`
  - `GooglePlayProrationMode.ImmediateWithTimeProration` has been replaced with `GooglePlayReplacementMode.WithTimeProration`
  - `GooglePlayProrationMode.ImmediateAndChargeProratedPrice` has been replaced with `GooglePlayReplacementMode.ChargeProratedPrice`
  - `GooglePlayProrationMode.ImmediateWithoutProration` has been replaced with `GooglePlayReplacementMode.WithoutProration`
  - `GooglePlayProrationMode.ImmediateAndChargeFullPrice` has been replaced with `GooglePlayReplacementMode.ChargeFullPrice`
  - `GooglePlayProrationMode.Deferred`has been replaced with `GooglePlayReplacementMode.Deferred`

### Fixed
- Apple - Added missing callbacks for StoreKit 2.
- Codeless - Fixed an issue where `PayoutDefinition` defined in the IAP Catalog was not being used.
- IAP Catalog - Fixed an issue where `CatalogPopupProductType` was on the wrong namespace (`Editor` instead of `UnityEditor.Purchasing`).
- IAP Catalog - Fixed an issue where the `Unknown` product type was available in the catalog.
- Fake Store - Fixed error caused by adding transform component to `UIFakeStore`.

## [5.0.0-pre.3] - 2024-12-16
### Added
- Apple - Updated to [StoreKit 2](https://developer.apple.com/storekit/).
  - All features previously in StoreKit 1 are still supported.
  - New features from StoreKit 2 will be supported in a later release.
  - StoreKit 1 is no longer supported and iOS devices will require iOS 15.0 or later.
  - Added support for AppAccountToken, allowing associating purchases with an app-specific account identifier. It can be set using `SetAppAccountToken(Guid token)` on the StoreExtendedService (e.g., `IAppleStoreExtendedService.SetAppAccountToken`), and it is also exposed in the IAppleOrderInfo interface for better integration with order details. For more details, see [AppAccountToken documentation](https://developer.apple.com/documentation/storekit/transaction/appaccounttoken).
- Apple - Updated PrivacyInfo.xcprivacy to reflect that IAP no longer uses required reason API.

### Changed
- Apple - CrossPlatformValidator is no longer used for receipt validation for Apple since StoreKit2 does it.
- Apple - Receipt obfuscation for Apple has been removed.
- Apple - `Product.appleProductIsRestored` is now obsolete since it's no longer used with StoreKit2.

### Fixed
- Fixed Non-Consumables being treated as Consumables (introduced by Unity IAP 5.0.0-pre.1)

## [5.0.0-pre.1] - 2024-07-26
In-app purchasing 5.0.0 is a major overhaul of this package.
Consult the `Coded IAP 5.0.0 Sample` for a complete example of how to use this new version.

### Added
- Retry Policies:
  - Add `StoreService.Connect` method which initiates the connection to the store.
  - Add `IRetryPolicy` interface that can be implemented to provide a custom retry
    policy. `IRetryPolicy.ShouldRetry(IRetryPolicyInformation)` determines if the request should retried and can wait
    before retrying.
  - Add basic implementations of the `IRetryPolicy` such as `ExponentialRetryPolicy`
    , `MaximumNumberOfAttemptsRetryPolicy`, `NoRetriesPolicy` and `TimeLimitRetryPolicy`.
- New callbacks on IAP Button and IAP Listener for all the events

### Fixed:
- Apple - Fixed `SubscriptionPeriodUnit` to return the correct values: Week = 1, Month = 2 (previously Month = 1, Week = 2)
- Apple - Fixed isFamilyShareable on tvOS to be only available on supported versions (14.0 and above).

### Changed
- IAP logs are prefixed with `InAppPurchasing`.
- IAP Catalog
  - Removed `Apple Configuration`, `Google Configuration` and `Catalog Export` from IAP Catalog.
  - Moved the Google Configuration `Price` under `Descriptions` which is displayed when products havn't been retrieved yet or in Fake Store
- Assemblies starting with `UnityEngine.Purchasing` have been renamed to `Unity.Purchasing`

### Removed
- Support for Windows Store (Universal Windows Platform) 
- Support for the Unity 2020 Editor and Engine. Please upgrade to Unity 2021.3 or later.
- Android - Support for the Unity Distribution Portal via the In-App Purchasing package. You may still use the Unity Distribution Portal in older versions of In-App Purchasing, or by writing your own implementation of the Unity Distribution Portal SDK directly, or as a custom store.
- Support for Legacy Analytics (com.unity.modules.unityanalytics). Please use Unity Game Services Analytics instead (com.unity.services.analytics).

## [4.12.1] - 2024-07-11
### Changed
- Apple - The change where `Product.appleProductIsRestored` was no longer sent to `ProcessPurchase` has been reverted.

### Fixed
- GooglePlay - Fixed an issue where a warning was output in the logs when retrieving purchases.

## [4.12.1-pre.4] - 2024-07-02
### Fixed
- GooglePlay - Fixed an issue that happens on Windows when disabling the IAP Dependencies.
- GooglePlay - Fixed an `InvalidOperationException` that could occur when obtaining purchases. (Since Unity IAP 4.6.0)

## [4.12.1-pre.3] - 2024-06-26
### Changed
- Apple - Retrieved purchases from the store will be considered as `appleProductIsRestored`.
- Apple - `Product.appleProductIsRestored` will no longer be sent to `ProcessPurchase` since they have already been processed.
- Apple - The changes above will improve Analytics data by avoiding duplicate purchase events.

### Fixed
- GooglePlay - Fixed an issue where dependencies were added after dependency resolution happened resulting in an error.
- GooglePlay - Fixed `Product.receipt`'s `price_amount_micros` returning the price instead of the price in micro-units.
- GooglePlay - Fixed `NullReferenceException` occurring when retrieving products on Unity Engine 2021.2 and earlier.
- GooglePlay - Fixed `OnProductReceived` callback not being fired with an invalid ProductID.

## [4.12.1-pre.1] - 2024-06-06
### Fixed
- GooglePlay - Fixed errors related to `CloneReference` on Unity Engine 2021.1.

### Removed
- Removed unnecessary Android dependency, `androidx.activity:activity-compose:1.3.1`, which could cause conflicts with other plugins.

## [4.12.0] - 2024-06-04
### Added
- GooglePlay - `IGooglePlayStoreExtensions.GetObfuscatedAccountId(Product product)` has been added to obtain the obfuscated account ID of the purchase set with `IGooglePlayConfiguration.SetObfuscatedAccountId`.
- GooglePlay - `IGooglePlayStoreExtensions.GetObfuscatedProfileId(Product product)` has been added to obtain the obfuscated profile ID of the purchase set with `IGooglePlayConfiguration.SetObfuscatedProfileId`.
- Apple - Added visionOS support

### Changed
- Upgraded `com.unity.services.core` from 1.8.2 to 1.12.5 to include their Apple privacy manifest.
- GooglePlay - Dependencies are now injected in the gradle files. The Billing aar is no longer included.
- GooglePlay - Billing Library updated to 6.2.1 (was previously 5.2.1). No new feature support was added. Subscriptions must still have only 1 base plan.
- GooglePlay - Updated the internal implementation to use `productDetails` instead of `skuDetails` to solve the `setOfferToken` warning issued by Google.
- GooglePlay - `IGooglePlayStoreExtensions.GetPurchaseState(Product product)` has been updated to use the [getPurchaseState() instead of getOriginalJson()](https://developer.android.com/google/play/billing/integrate#pending). This change will make the purchase state more reliable.
- GooglePlay - `IGooglePlayStoreExtensions.ConfirmSubscriptionPriceChange` has been marked `[Obsolete]` as it is no longer supported since Google Play Billing Library 6.0.0. For alternatives, see the [price changes guide](https://developer.android.com/google/play/billing/price-changes).
- GooglePlay - `IStoreListener.OnInitializeFailed` for `InitializationFailureReason.PurchasingUnavailable` will now return the BillingResponseCode when product retrieval is successful, but an error occured and no products were returned.

### Fixed
- Fixed `OnPurchaseFailed` - It now returns the `productId` (previously the `transactionId`) in the `PurchaseFailureDescription` when the product isn't available for purchase.
- Fixed a NullReferenceException when retrieving products on Unity Engine 2020.

### Removed
- GooglePlay - The `iconUrl` and `skuDetailsToken` sub-entry to the `Product.receipt`'s `"Payload"`'s `"skuDetails"` will now return an empty string since they are no longer supported.

## [4.11.0] - 2024-03-06
### Added
- GooglePlay - `IGooglePlayConfiguration.SetMaxConnectionAttempts(int maxConnectionAttempts)` has been added to specify the max connection attempts to the Google Play Store.
- Apple - Added privacy manifest to comply with Apple's new privacy requirements. More details on how the Unity Engine supports this can be found [here](https://forum.unity.com/threads/apple-privacy-manifest-updates-for-unity-engine.1529026/).
- Added `ConfigurationBuilder.logUnavailableProducts` to specify if unavailable products should be logged.

### Changed
- GooglePlay - The default max connection attempt to the Google Play Store has been increased from 1 to 3. See `IGooglePlayConfiguration.SetMaxConnectionAttempts` to configure this to a different value.
- Apple - The log when retrieving products (SKProductsResponse) now also contains the invalid products count.
- Improved `IStoreListener.OnInitializeFailed` for `InitializationFailureReason.NoProductsAvailable` by adding a message to clarify whether the store returned products or not.

### Fixed
- GooglePlay - Fixed AndroidJavaObject not being disposed causing a global reference table overflow in an edge case.
- GooglePlay - Fixed bug causing BillingClient duplication resulting in ANR.
- Apple - Fixed isFamilyShareable on tvOS to be only available on supported versions (14.0 and above).
- Apple - Error codes when a purchase fails now always returns the code from Apple instead of defaulting to `SKErrorUnknown`.
- Fixed Analytics' transactionServer being null. 

## [4.10.0] - 2023-09-07
### Changed
- Unity Distribution Portal - IAP will retract support for UDP at some point in the near future (Announcement TBD). Until then, all UDP features will continue to function, but the public interfaces, as well as some private functions are now marked `[Obsolete]`. In the next major update these will all be removed and UDP will cease to function with that version of In-App Purchasing and those that follow. 
- Unity Distribution Portal - If the editor is unable to connect to the UDP backend, the developer can now use some UDP catalog features in offline mode. This allows the developer to continue to enter prices, meaning that prices will need to be synced manually. In this case, we strongly suggest you sync your prices properly once connection is re-established. A warning message will display in the Catalog if the editor is unable to connect to the UDP backend. 
- Analytics - The Legacy Analytics built-in module, com.unity.modules.unityanalytics, is now no longer a dependency. You may now remove it from your project if you don't use it. Make sure it is in your project if you do use it.
- Project Settings - In the Services Project Settings page of the Editor, we have changed the endpoint from which the Google Play Key is obtained. Also, instead of setting the key directly in the editor, there is now a dashboard link to set it directly on the backend to avoid future errors.

### Fixed
- Google Play - Some versions of the Unity Editor compiler were stripping `GooglePurchaseUpdatedListener.onPurchasesUpdated`, which was assigned as a callback to the Google Billing module, causing a lack of purchase failure callbacks, and logging `"No such proxy method:"`. Also fixed this for `BillingClientStateListener.onBillingServiceDisconnected`, `BillingClientStateListener.onBillingSetupFinished` and `SkuDetailsResponseListener.onSkuDetailsResponse`.

## [4.9.4] - 2023-08-01
### Changed
- Google Play - Billing Library updated to 5.2.1 (was previously 5.1.0). No new feature support was added, this is simply to add compatibility with Android 14.
- Apple - Using the CrossPlatformValidation (or AppleValidator), receipts will now be validated if their certificate chain is encoded in SHA-256 instead of SHA-1. Old receipts encoded in SHA-1 will still be validated. See [Apple Technical Note](https://developer.apple.com/documentation/technotes/tn3138-handling-app-store-receipt-signing-certificate-changes).

## [4.9.3] - 2023-05-17
### Changed
- Analytics events are now sent when a purchase has been confirmed (`ConfirmPendingTransaction` or `ProcessPurchase` returning `PurchaseProcessingResult.Complete`). This will improve the accuracy of revenue tracking by no longer considering pending purchases.
- Updated `Product.transactionID`, `Product.hasReceipt` and `Product.receipt` documentation to include pending transaction use cases.
- Updated samples to use `IDetailedStoreListener` and its improved `OnPurchaseFailed` callback.
- Added a new `RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback)` callback containing more information when the errorCallback is invoked in `IAppleExtensions : IStoreListener`.

### Fixed
- `OnPurchaseFailed` will no longer log an error when there's only new IAP Buttons with no IAP Listener.
- Apple - Improved the accuracy of `Product.appleProductIsRestored` when using the restore transaction button. These will now correctly be flagged as true.
- Codeless - `OnPurchaseFailed(Product, PurchaseFailureDescription)` callback was not invoked in `IAP Listener`

## [4.8.0] - 2023-04-12
### Added
- Added new [IAP Button](https://docs.unity3d.com/Packages/com.unity.purchasing@4.8/manual/CodelessIAPButton.html) in the editor. This new button allows for more UI customization.  The new button will no longer update the button fields by default.
- Added a new event `OnProductFetched(Product)` to the [IAP Listener](https://docs.unity3d.com/Packages/com.unity.purchasing@4.8/manual/IAPListener.html) and to the [IAP Button](https://docs.unity3d.com/Packages/com.unity.purchasing@4.8/manual/CodelessIAPButton.html) it is called after fetching products from the app stores.
- Added a new `OnPurchaseFailed(Product, PurchaseFailureDescription)` callback containing more information on the failed purchase in `IDetailedStoreListener : IStoreListener`

### Changed
- [IAP Button](https://docs.unity3d.com/Packages/com.unity.purchasing@4.8/manual/IAPButton.html) is now obsolete.
- Google Play - Billing Library update from version 4.0.0 to 5.1.0 [Google Release Notes](https://developer.android.com/google/play/billing/release-notes).
    New Google Billing features are not supported yet, they will be included in a future major update.
- Removed the nullable operator `?` from public interfaces and classes.
- `IStoreListener.OnPurchaseFailed` is now obsolete.
- When present, Analytics 4.4.0 and above will now use the new interface `IAnalyticsStandardEventComponent` from Services Cores 1.8.1.
- Upgraded `com.unity.services.core` from 1.5.2 to 1.8.1.

### Fixed
- Samples - Some samples had IAP 4.6.0 `IStoreListener` changes not completely implemented causing compilation errors.

## [4.7.0] - 2023-02-09
### Added
- Added `storeSpecificErrorCode` to `PurchaseFailureDescription.message` when available.

### Fixed
- Unity IAP will consider the call to `UnityPurchasing.initialize` completed before invoking the correct callback `IStoreListener.OnInitialized` or `IStoreListener.OnInitializeFailed`. This prevents these callbacks from being invoked more than once per initialization.
- GooglePlay - Fixed `No such proxy method` exception in our representation of `BillingClientStateListener.onBillingServiceDisconnected()` introduced by Unity IAP 4.6.0 
- Apple - Fixed a `NullReferenceException` happening when the receipt isn't found.

### Changed
- Removed `com.unity.services.analytics` from the IAP SDK dependencies

## [4.6.0] - 2023-02-02
### Added
- Added a new restore transaction callback `RestoreTransactions(Action<bool, string> callback)` to obtain the error string when RestoreTransactions is not successful (`IAppleExtensions` and `IGooglePlayStoreExtensions`).
- Added a new initialize failed callback `IStoreListener.OnInitializeFailed(InitializationFailureReason, string)` to obtain the error string when OnInitializeFailed is invoked.
- Added a new setup failed callback `IStoreCallback.OnSetupFailed(InitializationFailureReason, string)` to obtain the error string when OnSetupFailed is invoked.
- Added a new FetchAdditionalProducts. The failCallback contains an error string. `IStoreController.FetchAdditionalProducts(HashSet<ProductDefinition>, Action, Action<InitializationFailureReason, string>)`
- Apple - `Product.appleOriginalTransactionId` : Returns the original transaction ID. This field is only available when the purchase was made in the active session.
- Apple - `Product.appleProductIsRestored` : Indicates whether the product has been restored.
- GooglePlay - `IGooglePlayConfiguration.SetFetchPurchasesExcludeDeferred(bool exclude)` has been added to revert to the previous behaviour. This is not recommended and should only be used if `Deferred` purchases are handled in your `IStoreListener.ProcessPurchase`.
- GooglePlay - `IGooglePlayStoreExtensions.GetPurchaseState(Product product)` has been added to obtain the `GooglePurchaseState` of a product.
- GooglePlay - Added missing values to `GoogleBillingResponseCode` in order to output it in `PurchaseFailureDescription`'s message when available.
- Codeless - Added to the [IAP Button](https://docs.unity3d.com/Packages/com.unity.purchasing@4.6/manual/IAPButton.html) the option to add a script for the On Transactions Restored: `void OnTransactionsRestored(bool success, string? error)`

### Changed
- Upgraded `com.unity.services.core` from 1.3.1 to 1.5.2
- Upgraded `com.unity.services.analytics` from 4.0.1 to 4.2.0
- The old OnInitializeFailed `OnInitializeFailed(InitializationFailureReason error)` was marked `Obsolete`
- The old OnSetupFailed `OnSetupFailed(InitializationFailureReason reason)` was marked `Obsolete`
- The old FetchAdditionalProducts `FetchAdditionalProducts(HashSet<ProductDefinition> additionalProducts, Action successCallback, Action<InitializationFailureReason> failCallback)` was marked `Obsolete`
- The old restore transaction callback `RestoreTransactions(Action<bool> callback)` was marked `Obsolete` (`IAppleExtensions` and `IGooglePlayStoreExtensions`).
- Apple - Transactions received from Apple that are invalid (where the product is not entitled) will no longer output the `Finishing transaction` log. This only affects transactions that never reached the `ProcessPurchase`.
- GooglePlay - The enum `GooglePurchaseState` now recognizes `4` as `Deferred`.

### Fixed
- Analytics - A ServicesInitializationException introduced in Analytics 4.3.0 is now handled properly.
- Analytics - Fixed an issue where transactions events were invalidated when there was no localization data for a product.
- GooglePlay - Fixed a `NullReferenceException` when querying sku details while the BillingClient is not ready.
- GooglePlay - Fixed [Application Not Responding (ANR)](https://developer.android.com/topic/performance/vitals/anr) when foregrounding the application while disconnected from the Google Play Store.
- GooglePlay - Limited the occurence of `PurchasingUnavailable` errors when retrieving products while in a disconnected state to once per connection.
- GooglePlay - `Deferred` purchases are, by default, no longer sent to `IStoreListener.ProcessPurchase` when fetching purchases. This avoids the possibility of granting products that were not paid for. These purchases will only be processed once they become `Purchased`. This can be reverted with `IGooglePlayConfiguration.SetFetchPurchasesExcludeDeferred(bool exclude)` to not exclude them, but `Deferred` purchases will need to be handled in `IStoreListener.ProcessPurchase`.
- Unity IAP will consider the call to `UnityPurchasing.initialize` completed before invoking the correct callback `IStoreListener.OnInitialized` or `IStoreListener.OnInitializeFailed`. This prevents these callbacks from being invoked more than once per initialization.

## [4.5.2] - 2022-10-28
### Fixed
- Removed unused exception variable causing a compiler warning CS0168.
- Telemetry - Calls to telemetry reporting were occasionally tripping a `NullReferenceException`, `IndexOutOfRangeException` or `KeyNotFoundException`,  for some users. These exceptions are now caught safely and logged. These failures are also mitigated by moving all Telemetry calls to the main thread. Issue noticed in IAP 4.4.1, but may be older.
- Apple - Optimized memory usage when processing transactions to prevent out of memory crash when processing transactions on launch.
- Batch Mode - Calls to `UnityPurchasingEditor.TargetAndroidStore` to select UDP will now successfully check UDP package installation and log an error instead of throwing a blocking popup when executed as part of a Batch Mode command.
- Analytics - Removed escape characters for receipt JSON which was causing parsing issues in the backend. 
- GooglePlay - Fixed a bug causing a crash when retrying to finish a transaction while disconnected

## [4.5.1] - 2022-10-13
### Fixed
- GooglePlay - Fixed deferred purchases being processed when the app is foregrounded. Issue introduced in Unity IAP 4.5.0.
- GooglePlay - Fixed a `NullReferenceException` in `DequeueQueryProducts` happening when launching the app. Issue introduced in Unity IAP 4.2.0.
- Analytics - Fixed a `NullReferenceException` when reporting failed transactions of purchase unavailable products. Issue introduced in Unity IAP 4.2.0.
- Analytics - Legacy Analytics will no longer report events in custom UGS environments, which would cause misreported live sales figures. Issue introduced in Unity IAP 4.2.0.

## [4.5.0] - 2022-09-23
### Added
- Apple - Add support for [Family Sharing](https://developer.apple.com/app-store/subscriptions/#family-sharing).
  - API `IAppleConfiguration.SetEntitlementsRevokedListener(Action<List<Product>>` called when entitlement to a products are revoked. The `Action` will be called with the list of revoked products. See documentation "Store Guides" > "iOS & Mac App Stores" for a sample usage.
  - API - Product metadata is now available in `AppleProductMetadata` from `ProductMetadata.GetAppleProductMetadata()` via `IStoreController.products`.
  - API `AppleProductMetadata.isFamilyShareable` indicated if the product is family shareable.
  - `Apple App Store - 11 Family Sharing` sample that showcases how to use Unity IAP to manage family shared purchases.

### Fixed
- GooglePlay - Processing out-of-app purchases such as Promo codes no longer requires the app to be restarted. The
  purchase will be processed the next time the app is foregrounded. Technical limitation: In the case of promo codes, if
  the app is opened while the code is redeemed, you might receive an additional call
  to `IStoreListener.OnPurchaseFailed` with `PurchaseFailureReason.Unknown`. This can be safely ignored.
- GooglePlay - Fixed a `NullReferenceException` that would rarely occur when retrieving products due to a concurrency issue introduced in Unity IAP 4.2.0

## [4.4.1] - 2022-08-11
### Fixed
- GooglePlay - Fixed NullReferenceException and ArgumentException that would rarely occur due to a concurrency issue introduced in Unity IAP 4.2.0
- Amazon - Set android:export to true to support Android API level 31+

## [4.4.0] - 2022-07-11
### Added
- GooglePlay - Google Play Billing Library version 4.0.0.
  - The Multi-quantity feature is not yet supported by the IAP package and will come in a future update. **Do not enable `Multi-quantity` in the Google Play Console.**
  - Add support for
      the [IMMEDIATE_AND_CHARGE_FULL_PRICE](https://developer.android.com/reference/com/android/billingclient/api/BillingFlowParams.ProrationMode#IMMEDIATE_AND_CHARGE_FULL_PRICE)
      proration mode. Use `GooglePlayProrationMode.ImmediateAndChargeFullPrice` for easy access.
  - The `"skuDetails"` in the receipt json is now an array of the old structure, not just one object. It will only have one element in most cases, so if this is being parsed in your app, treat it like an array and get the first element by default. 

### Fixed
- GooglePlay - Fix `IGooglePlayConfiguration.SetDeferredPurchaseListener`
  and `IGooglePlayConfiguration.SetDeferredProrationUpgradeDowngradeSubscriptionListener` callbacks sometimes not being
  called from the main thread.
- GooglePlay - When configuring `IGooglePlayConfiguration.SetQueryProductDetailsFailedListener(Action<int> retryCount)`, the action will be invoked with retryCount starting at 1 instead of 0.
- GooglePlay - Added a validation when upgrading/downgrading a subscription that calls `IStoreListener.OnPurchaseFailed` with `PurchaseFailureReason.ProductUnavailable` when the old transaction id is empty or null. This can occur when attempting to upgrade/downgrade a subscription that the user doesn't own.

## [4.3.0] - 2022-06-16
### Added
- GooglePlay - API `IGooglePlayConfiguration.SetQueryProductDetailsFailedListener(Action<int>)` called when Unity IAP fails to query product details. The `Action` will be called on each query product details failure with the retry count. See documentation "Store Guides" > "Google Play" for a sample usage.

## [4.2.1] - 2022-06-14
### Fixed
- Downgrade `com.unity.services.core` from 1.4.1 to 1.3.1 due to a new bug found in 1.4.1

## [4.2.0] - 2022-06-13

### Added
- Feature to automatically initialize **Unity Gaming Services** through the catalog UI. Please see the [documentation](https://docs.unity3d.com/Packages/com.unity.purchasing@4.2/manual/UnityIAPInitializeUnityGamingServices.html) for more details.

### Changed
- The In-App Purchasing package now requires **Unity Gaming Services** to have been initialized before it can be used. 
For the time being **IAP** will continue working as usual, but will log a warning if **Unity Gaming Services** has not been initialized.
In future releases of this package, initializing **Unity Gaming Services** will be mandatory. Please see the [documentation](https://docs.unity3d.com/Packages/com.unity.purchasing@4.2/manual/UnityIAPInitializeUnityGamingServices.html) for more details.

## [4.2.0-pre.2] - 2022-04-28

### Added
- Support for Unity Analytics TransactionFailed event.
- Sample showcasing how to initialize [Unity Gaming Services](https://unity.com/solutions/gaming-services) using the [Services Core API](https://docs.unity.com/ugs-overview/services-core-api.html)

### Changed
- The Analytics notice in the In-App Purchasing service window has been removed for Unity Editors 2022 and up.

## [4.2.0-pre.1] - 2022-04-07

### Added
- Support for the [new Unity Analytics](https://unity.com/products/unity-analytics) [transaction event](https://docs.unity.com/analytics/AnalyticsSDKAPI.html#Transaction).
- The package will now send telemetry diagnostic and metric events to help improve the long-term reliability and performance of the package.

### Changed
- The minimum Unity Editor version supported is 2020.3.
- The In-App Purchasing service window now links to the [new Unity Dashboard](https://dashboard.unity3d.com/) for Unity Editors 2022 and up.

### Fixed
- GooglePlay - Fixed OnInitializeFailed never called if GooglePlay BillingClient is not ready during initialization.
- GooglePlay - GoogleBilling is allowed to initialize correctly even if the user's Google account is logged out, so long as it is linked. The user will need to log in to their account to continue making purchases.
- Fixed a build error `DirectoryNotFoundException` that occurred when the build platform was iOS or tvOS and the build target was another platform.

## [4.1.5] - 2022-05-17

### Fixed
- GooglePlay - Fixed a null reference exception introduced in Unity IAP 4.1.4 that could happen when cancelling an in-app purchase.

## [4.1.4] - 2022-03-30

### Fixed
- GooglePlay - Fixed issue where if an app is backgrounded while a purchase is being processed, 
an `OnPurchaseFailed` would be called with the purchase failure reason `UserCancelled`, even if the purchase was successful.

## [4.1.3] - 2022-01-11

### Fixed
- Removed deprecated UnityWebRequest calls, updating them to use safer ones. This avoids compiler warnings that may occur.
- Fixed a serious edge case where Apple StoreKit receipt parsing might fail, preventing validation. A portion of receipts on iOS could be affected and cause Unity IAP to freeze after the purchase completed, but before the SDK can finalize the purchase. The user will have to uninstall and reinstall your app in order to recover from this. Your customer service will have to refund the user's purchase or apply the purchase in some other way outside of Unity IAP. This bug was accidentally introduced in Unity IAP 4.1.0. To avoid encountering this problem with your app, we suggest you update to this version.

## [4.1.2] - 2021-11-15

### Fixed
- Various internal obsolete warnings have been removed, allowing the project to be compiled with errors as warnings enabled.

## [4.1.1] - 2021-10-28

### Changed
- A default store will be selected for each platform. For Android the default store will be Google. All other platforms already had default stores.

## [4.1.0] - 2021-09-20

### Added
- Apple - Add support for receipt validation with [StoreKit Test](https://developer.apple.com/documentation/Xcode/setting-up-storekit-testing-in-xcode). See the [Receipt Validation Obfuscator manual](https://docs.unity3d.com/Packages/com.unity.purchasing@4.0/manual/UnityIAPValidatingReceipts.html) for a usage recommendation. See also the [sample](https://docs.unity3d.com/Packages/com.unity.purchasing@4.0/manual/Overview.html#learn-more) "05 Local Receipt Validation" for an example.
- GooglePlay - Add support for controlling automatic fetching of purchases at initialization, with `IGooglePlayConfiguration.SetFetchPurchasesAtInitialize(bool)`. Use to help distinguish previously seen purchases from new purchases. Then to fetch previously seen purchases use `IGooglePlayExtensions.RestorePurchases(Action<bool>)`.

### Changed
- Menu items for this package were renamed from *Unity IAP -> In-App Purchasing* and have been moved from *Window > Unity IAP* to *Services > In-App Purchasing*.
- Choosing an Android app store target before building the Android Build Target is now required. A build error will be emitted otherwise. Set this with the Store Selector window (*Services > In-App Purchasing > Switch Store ...*) or the API (`UnityPurchasingEditor.TargetAndroidStore()`). The default Android app store is now AppStore.NotSpecified and is visible in the window as `<Select a targeted store>`. Previously the default app store was the Google Play Store for the Android Build Target. See the [Store Selector documentation](https://docs.unity3d.com/Packages/com.unity.purchasing@4.1/manual/StoreSelector.html) for more
- Apple - Workaround rare crash seen if `nil` `NSLocaleCurrencyCode` is received when extracting localized currency code from `[SKProduct priceLocale]` when fetching products. Substitutes [ISO Unknown Currency code "XXX"](https://en.wikipedia.org/wiki/ISO_4217#X_currencies) into `ProductMetadata.isoCurrencyCode`.
- Removed warning log `Already recorded transaction`.
- Codeless - The default setting for enabling Codeless Auto Initialization in new projects' catalogs is now true instead of false. (As seen in the Catalog Editor as "Automatically initialize UnityPurchasing (recommended)").

### Fixed
- Fixed warning, missing await for async call in ExponentialRetryPolicy.cs

### Removed
- Removed the original and complex Unity IAP sample known as "Example", or "IAP Demo". Please use the recently added [samples](https://docs.unity3d.com/Packages/com.unity.purchasing@4.0/manual/Overview.html#learn-more) for a granular introduction to In-App Purchasing features. 

## [4.0.3] - 2021-08-18
### Added
- Added samples to the [Package Manager Details view](https://docs.unity3d.com/Manual/upm-ui-details.html):
  - Apple Sample - Restoring Transactions
  - Apple Sample - Handling Deferred Purchases
  - Apple Sample - Detecting Fraud
  - Apple Sample - Getting Introductory Prices
  - Apple Sample - Present Code Redemption Sheet
  - Apple Sample - Can Make Payments
  - Apple Sample - Retrieving Product Receipts
  - Apple Sample - Subscription Upgrade Downgrade
  - Apple Sample - Promoting Products
- Apple - Added support for fetching the current store promotion order of products on this device with `void IAppleExtensions.FetchStorePromotionOrder(Action<List<Product>> successCallback, Action errorCallback)`
- Apple - Added support for fetching the current store promotion visibility of a product on this device with `void FetchStorePromotionVisibilitySuccess(Product product, AppleStorePromotionVisibility visibility)`

### Fixed
- Apple - Fixed issue with unknown products being processed with `NonConsumable` type.

### Fixed
- GooglePlay - Fixed issue that led to purchases failing with a `ProductUnavailable` error when  fetching additional products multiple times in quick succession.
- GooglePlay - Fixed issue that led to purchases failing with a `ProductUnavailable` error when a game had been running for some time.
- GooglePlay - Fixed issue that led to initialization failing with a `NoProductsAvailable` error when the network is interrupted while initializing, requiring the user to restart the app. Now Unity IAP handle initialization with poor network
  connectivity by retrying periodically. This retry behavior is consistent with our Apple App Store's, and with the previous version of our Google Play Store's implementations.

### Changed
- Restructured [Manual documentation](https://docs.unity3d.com/Packages/com.unity.purchasing@4.0/manual/index.html) to improve readability.

## [4.0.0] - 2021-07-19
### Added
- Codeless Listener method to access the store configuration after initialization. 
  - `CodelessIAPStoreListener.Instance.GetStoreConfiguration`
- Several samples to the [Package Manager Details view](https://docs.unity3d.com/Manual/upm-ui-details.html) for com.unity.purchasing:
  - Fetching additional products
  - Integrating self-provided backend receipt validation
  - Local receipt validation
  - Google Play Store - Upgrade and downgrade subscriptions
  - Google Play Store - Restoring Transactions
  - Google Play Store - Confirming subscription price change
  - Google Play Store - Handling Deferred Purchases
  - Google Play Store - Fraud detection
  - Apple App Store - Refreshing app receipts
- Google Play - `GooglePlayProrationMode` enum that represent Google's proration modes and added `IGooglePlayStoreExtensions.UpgradeDowngradeSubscription` using the enum.

### Fixed
- GooglePlay - Fixed [Application Not Responding (ANR)](https://developer.android.com/topic/performance/vitals/anr) error at `Product` initialization. The Google Play `SkuDetailsResponseListener.onSkuDetailsResponse` callback is now quickly handled.
- Amazon - Fixed `Product.metadata.localizedPrice` incorrectly being `0.00` for certain price formats.
- Apple, Mac App Store - Fixes Apple Silicon "arm64" support, missing from unitypurchasing bundle.

### Changed
- Reorganized and renamed APIs:
  - `CodelessIAPStoreListener.Instance.ExtensionProvider.GetExtension` to `CodelessIAPStoreListener.Instance.GetStoreExtensions` to match the new `GetStoreConfiguration` API, above
  - `IGooglePlayStoreExtensions.NotifyDeferredProrationUpgradeDowngradeSubscription` to `IGooglePlayConfiguration.NotifyDeferredProrationUpgradeDowngradeSubscription`
  - `IGooglePlayStoreExtensions.NotifyDeferredPurchase` to `IGooglePlayConfiguration.NotifyDeferredPurchase` 
  - `IGooglePlayStoreExtensions.SetDeferredProrationUpgradeDowngradeSubscriptionListener` to `IGooglePlayConfiguration.SetDeferredProrationUpgradeDowngradeSubscriptionListener` 
  - `IGooglePlayStoreExtensions.SetDeferredPurchaseListener` to `IGooglePlayConfiguration.SetDeferredPurchaseListener`
  - `IGooglePlayStoreExtensions.SetObfuscatedAccountId` to `IGooglePlayConfiguration.SetObfuscatedAccountId` 
  - `IGooglePlayStoreExtensions.SetObfuscatedProfileId` to `IGooglePlayConfiguration.SetObfuscatedProfileId`
- Apple - Change the order of execution of the post-process build script, which adds the `StoreKitFramework` such that other post-process build scripts can run after it.
- Changed the __Target Android__ Menu app store selection feature to display a window under `Window > Unity IAP > Switch Store...`. To set the app store for the next build, first use __Build Settings__ to activate the Android build target. 
- For the future Unity 2022
  - Moved Unity IAP menu items from `Window > Unity IAP > ...` to  `Services > In-App Purchasing > ...`
  - Updated and added new functionnality to the `Services > In-App Purchasing` window in the `Project Settings`. The `Current Targeted Store` selector and `Receipt Obfuscator` settings are now accessible from this window.

### Removed
- Samsung Galaxy - Removed Samsung Galaxy Store in-app purchasing support. Use the [Unity Distribution Portal](https://unity.com/products/unity-distribution-portal) for the continued support of the Samsung Galaxy Store.
    - All related classes and implementations have been removed including `AppStore.SamsungApps`.
- Removed the following obsolete API:
  - `CloudCatalogImpl`
  - `CloudCatalogUploader`
  - `CloudJSONProductCatalogExporter`
  - `EventDestType`
  - All `GooglePlayReceipt` constructors. Use `GooglePlayReceipt(string productID, string orderID, string packageName, string purchaseToken, DateTime purchaseTime, GooglePurchaseState purchaseState)` instead.
  - `IAndroidStoreSelection.androidStore`
  - `IDs.useCloudCatalog`
  - `IGooglePlayConfiguration.SetPublicKey`
  - `IGooglePlayConfiguration.UsePurchaseTokenForTransactionId`
  - `IGooglePlayConfiguration.aggressivelyRecoverLostPurchases`
  - `IGooglePlayStoreExtensionsMethod.FinishAdditionalTransaction`
  - `IGooglePlayStoreExtensionsMethod.GetProductJSONDictionary`
  - `IGooglePlayStoreExtensionsMethod.IsOwned`
  - `IGooglePlayStoreExtensionsMethod.SetLogLevel`
  - `IManagedStoreConfig`
  - `IManagedStoreExtensions`
  - `IStoreCallback.OnPurchasesRetrieved`. Use `IStoreCallback.OnAllPurchasesRetrieved` instead.
  - `Promo`
  - `StandardPurchasingModule.Instance(AndroidStore)`. Use `StandardPurchasingModule.Instance(AppStore)` instead.
  - `StandardPurchasingModule.androidStore`. Use `StandardPurchasingModule.appStore` instead.
  - `StandardPurchasingModule.useMockBillingSystem`. Use `IMicrosoftConfiguration` instead.
  - `StoreTestMode`
  - `UnityPurchasingEditor.TargetAndroidStore(AndroidStore)`. Use `TargetAndroidStore(AppStore)` instead.
  - `WinRT` class. Use `WindowsStore` instead.
  - `WindowsPhone8` class. Use `WindowsStore` instead.
  
## [3.2.3] - 2021-07-08
### Fixed
- GooglePlay - Fix `DuplicateTransaction` errors seen during purchase, after a purchase had previously been Acknowledged with Google.
- GooglePlay - Fix `DuplicateTransaction` errors seen after a user starts a purchase on a game with Unity IAP 1.x or 2.x, quits their game, upgrades their game to include a version of Unity IAP 3.x, and tries to finish consuming / completing that old purchase.

## [3.2.2] - 2021-06-02
### Added
- Sample to the [Package Manager Details view](https://docs.unity3d.com/Manual/upm-ui-details.html) for com.unity.purchasing:
  - Buying consumables

### Fixed
- WebGL - While WebGL is not supported with an included app store implementation, the WebGL Player will no longer crash when the `StandardPurchasingModule.Initialize` API is called if Project Settings > Player > WebGL > Publishing Settings > Enable Exceptions > "Explicitly Thrown Exceptions Only" or "None" are set.
- Amazon - Better support for Android R8 compiler. Added minification (Project Settings > Player > Publishing Settings > Minify) "keep" ProGuard rules.

## [3.2.1] - 2021-05-18
### Changed
- Manual and API documentation updated. 

## [3.2.0] - 2021-05-17
### Added
- GooglePlay - Automatic resumption of initialization when a user's device initially does not have a Google account, and they correct that Android setting without killing the app, then they resume the app. NOTE this does not impact Unity IAP's behavior when a user removes their Google account after initialization.
- GooglePlay - API `IGooglePlayConfiguration.SetServiceDisconnectAtInitializeListener(Action)` called when Unity IAP fails to connect to the underlying Google Play Billing service. The `Action` may be called multiple times after `UnityPurchasing.Initialize` if a user does not have a Google account added to their Android device. Initialization of Unity IAP will remain paused until this is corrected. Inform the user they must add a Google account in order to be able to purchase. See documentation "Store Guides" > "Google Play" for a sample usage.
- GooglePlay - It is now possible to check if a purchased product is pending or not by calling IsPurchasedProductDeferred() from GooglePlayStoreExtensions.
- UDP - RegisterPurchaseDeferredListener in IUDPExtensions can be used to assign a callback for pending purchases.

### Fixed
- GooglePlay - Receipts for Pending purchases are now UnifiedReceipts and not raw Google receipts. Any parsers you have for these can extract the raw receipt json by parsing the "Payload" field.
- Editor - The Fake Store UI used in Play Mode in the Editor, as well as some unsupported platforms has been restored. A null reference exception when trying to make a purchase no longer occurs.
- UDP - Added a null check when comparing Store-Specific IDs

### Changed:
- Samsung Galaxy - Support is being deprecated when not using Unity Distribution Portal as a target. The feature will be removed soon. Please use the Unity Distribution Portal package with IAP for full Samsung Galaxy support.

## [3.1.0] - 2021-04-15
### Added
- GooglePlay - Google Play Billing Library version 3.0.3.
  - Fixes a broken purchase flow when user resumed their app through the Android Launcher after interrupting an ongoing purchase. Now `IStoreListener.OnPurchaseFailed(PurchaseFailureDescription.reason: PurchaseFailureReason.UserCancelled)` is called on resumption. E.g. first the user initiates a purchase, then sees the Google purchasing dialog, and sends their app to the background via the device's Home key. They tap the app's icon in the Launcher, see no dialog, and, finally, the app will now receive this callback.

### Changed
- `string StandardPurchasingModule.k_PackageVersion` is obsolete and will incorrectly report `"3.0.1"`. Please use the new `string StandardPurchasingModule.Version` to read the correct current version of this package.
- Reduced logging, and corrected the severity of several logs.

### Fixed
- tvOS - build errors due to undesirable call to `[[SKPaymentQueue defaultQueue] presentCodeRedemptionSheet]` which will now only be used for iOS 14.
- tvOS, macOS - Builds missing Xcode project In-App Purchasing capability and StoreKit.framework.
- Security - Tangle files causing compilation errors on platforms not supported by Security: non-GooglePlay and non-Apple.
- GooglePlay - Subscription upgrade/downgrade using proration mode [DEFERRED](https://developer.android.com/reference/com/android/billingclient/api/BillingFlowParams.ProrationMode#DEFERRED) (via `IGooglePlayStoreExtensions.UpgradeDowngradeSubscription(string oldSku, string newSku, int desiredProrationMode)`) reported `OnPurchaseFailed` with `PurchaseFailureReason.Unknown`, when the deferred subscription upgrade/downgrade succeeded. This subscription change generates no immediate transaction and no receipt. Now a custom `Action<Product>` can be called when the change succeeds, and is set by the new `SetDeferredProrationUpgradeDowngradeSubscriptionListener` API:
  - Adds `IGooglePlayStoreExtensions.SetDeferredProrationUpgradeDowngradeSubscriptionListener(Action<Product> action)`. Sets listener for deferred subscription change events. Deferred subscription changes only take effect at the renewal cycle and no transaction is done immediately, therefore there is no receipt nor token. The `Action<Product>` is the deferred subscription change event. No payout is granted here. Instead, notify the user that the subscription change will take effect at the next renewal cycle.

## [3.0.2] - 2021-03-30

### Added
- Comprehensive manual and API documentation.

## [3.0.1] - 2021-03-08
### Removed
- Pre-release disclaimer.

## [3.0.0] - 2021-03-05

## [3.0.0-pre.7] - 2021-03-03
### Added
- GooglePlay - populate `Product.receipt` for `Action<Product>` parameter returned by `IGooglePlayStoreExtensions.SetDeferredPurchaseListener` callback

### Changed 
- WinRT - This feature is now shipped as C# code under assembly definitions instead of .dll files.
- Security - This feature is now shipped as C# code under assembly definitions instead of .dll files.
- Receipt Validation Obfuscator - The Tangle File Obfuscate function is now Editor-only and no longer part of the Runtime Security module.

### Fixed
- Windows Standalone - launches FakeStore when detected by StandardPurchasingModule; disentangled from WinRT
- Security - restored Receipt Validation Obfuscator Editor functionality
- GooglePlay - fix regression, avoiding exception when using IGooglePlayConfiguration while running on a non-Google target

## [3.0.0-pre.6] - 2021-02-09
### Fixed
- WinRT - There was a bad path being pointed to by the .dll's meta file, preventing compilation to this target.

## [3.0.0-pre.5] - 2021-01-12
### Added
- Apple - Support for [auto-renewable subscription Offer Codes](https://developer.apple.com/documentation/storekit/in-app_purchase/subscriptions_and_offers/implementing_offer_codes_in_your_app) on iOS and iPadOS 14 and later via `IAppleExtensions.PresentOfferRedemptionSheet()`. E.g. 

 ```csharp
public void ShowSubscriptionOfferRedemption(IExtensionProvider extensions)
{
    var appleExtensions = extensions.GetExtension<IAppleExtensions>();
    appleExtensions.PresentOfferRedemptionSheet();
}
```

### Fixed
 - Security and WinRT stub dlls and references to Analytics no longer break builds unsupported platforms like PS4, XboxOne, Switch and Lumin. These platforms are still unsupported but will no longer raise errors on build.  

### Removed
- Support for Facebook in-app purchasing is no longer provided. All classes and implementations have been removed.

## [3.0.0-pre.4] - 2020-10-09
- Fix builds for UWP

## [3.0.0-pre.3] - 2020-10-09
- First integration into Unity 2021
- Includes changes listed in [CHANGELOG-ASSETSTORE.md](CHANGELOG-ASSETSTORE.md), starting from version 1, ending 2020-10-09
- **This is the first release of the Unified *Unity In-App Purchasing*, combining the old package and its Asset Store Components.**

## [2.2.2] - 2021-01-19
- Fixed logs incorrectly formatted showing “purchases({0}): -id of product-”
- Renamed method IStoreCallback.OnPurchasesRetrieved to IStoreCallback.OnAllPurchasesRetrieved, deprecated old method name. This is to fix a problem when refreshing receipts.

## [2.2.1] - 2020-11-19
- Fixed exposure of function calls at runtime used by the Asset Store Package 2.2.0 and up.

## [2.2.0] - 2020-10-22
- Google Billing v3

## [2.1.2] - 2020-09-20
Fix migration tooling's obfuscator file destination path to target Scripts instead of Resources

## [2.1.1] - 2020-08-25
- Fix compilation compatibility with platforms that don't use Unity Analytics (ex: PS4)
- Fix compilation compatibility with "Scripting Runtime Version" option set to ".Net 3.5 Equivalent (Deprecated)" in Unity 2018.4

## [2.1.0] - 2020-06-29
- Source Code provided instead of precompiled dlls.
- Live vs Stub DLLs are now using asmdef files to differentiate their targeting via the Editor
- Fixed errors regarding failing to find assemblies when toggling In-App Purchasing in the Service Window or Purchasing Service Settings
- Fixed failure to find UI assemblies when updating the Editor version.
- Added menu to support eventual migration to In-App Purchasing version 3.

## [2.0.6] - 2019-02-18
- Remove embedded prebuilt assemblies.

## [2.0.5] - 2019-02-08
- Fixed Unsupported platform error

## [2.0.4] - 2019-01-20
- Added editor and playmode testing.

## [2.0.3] - 2018-06-14
- Fixed issue related to 2.0.2 that caused new projects to not compile in the editor. 
- Engine dll is enabled for editor by default.
- Removed meta data that disabled engine dll for windows store.

## [2.0.2] - 2018-06-12
- Fixed issue where TypeLoadException occured while using "UnityEngine.Purchasing" because SimpleJson was not found. fogbugzId: 1035663.

## [2.0.1] - 2018-02-14
- Fixed issue where importing the asset store package would fail due to importer settings.

## [2.0.0] - 2018-02-07
- Fixed issue with IAP_PURCHASING flag not set on project load.
