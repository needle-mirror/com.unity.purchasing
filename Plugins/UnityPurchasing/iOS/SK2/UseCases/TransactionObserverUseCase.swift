import Foundation
import StoreKit

/**
 This protocol observes the transactions and entitlements through the app lifecycle.
 It provide the interface to handle the cases when the product is purchased, verify the transaction, and update customer product status.
 */
@available(iOS 15.0, macOS 12.0, tvOS 15.0, visionOS 1.0, *)
public protocol TransactionObserverUseCaseProtocol {
    func addTransactionObserver()
    func checkVerified<T>(_ result: VerificationResult<T>) throws -> T
    func updateCustomerProductStatus() async
    func updatePurchasedIdentifier(_ purchaseDetail: PurchaseDetails) async
    func finishExpiredTransaction(_ transaction: Transaction, _ verificationResult: VerificationResult<Transaction>) async
    func finishRevokedTransaction(_ transaction: Transaction, _ verificationResult: VerificationResult<Transaction>) async
}

@available(iOS 15.0, macOS 12.0, tvOS 15.0, visionOS 1.0, *)
// @unchecked Sendable: required for the `Task.detached` capture of `self` in `listenForTransactions()`
// under Swift 6 strict concurrency. Safe because the only mutable state, `updateListenerTask`, is written
// once via the idempotent `addTransactionObserver()` and cancelled in `deinit` — never mutated concurrently.
public class TransactionObserverUseCase: TransactionObserverUseCaseProtocol, @unchecked Sendable {
    @Dependency private(set) var storeKitCallback: StoreKitCallbackDelegate

    var updateListenerTask: Task<Void, Error>? = nil

    deinit {
        updateListenerTask?.cancel()
    }

    // helper method to create PurchaseDetails with product information
    private func createPurchaseDetails(from verificationResult: VerificationResult<Transaction>) async -> PurchaseDetails {
        do {
            let transaction = try checkVerified(verificationResult)

            // StoreKitManager.getProduct now handles both cache and direct network lookup efficiently
            if let product = await StoreKitManager.instance.getProduct(for: transaction.productID) {
                return await PurchaseDetails(verificationResult: verificationResult, nativeProduct: product)
            }

            // Fallback without product
            printLog("Warning: Product information not available for transaction: \(transaction.productID)")
            return verificationResult.purchaseDetails()
        } catch {
            printLog("Error verifying transaction: \(error)")
            return verificationResult.purchaseDetails()
        }
    }

    /**
     Start a transaction listener as close to app launch as possible so you don't miss any transactions.
     */
    public func addTransactionObserver() {
        // Idempotent: the observer is registered once, during initialization (after FetchProducts).
        // Guarding against repeated calls prevents leaking the previous detached listener
        // (`deinit` only cancels the last handle) and transactions being delivered more than once.
        guard updateListenerTask == nil else { return }
        updateListenerTask = listenForTransactions()
    }

    /**
     Verify the VerificationResult. StoreKit does the transaction verification for us.
     */
    public func checkVerified<T>(_ result: VerificationResult<T>) throws -> T {
        // Check whether the JWS passes StoreKit verification.
        switch result {
        case .unverified:
            // StoreKit parses the JWS, but it fails verification.
            throw StoreError.failedVerification
        case .verified(let safe):
            // The result is verified. Return the unwrapped value.
            return safe
        }
    }

    /**
     Iterate through all of the user's purchased products. Check whether the transaction is verified and notifiy the user that the product is purchased.
     If it isn’t, catch `failedVerification` error.
     */
    public func updateCustomerProductStatus() async {
        for await result in Transaction.currentEntitlements {
            do {
                _ = try checkVerified(result)
                let purchaseDetails = await createPurchaseDetails(from: result)
                await updatePurchasedIdentifier(purchaseDetails)
            } catch {
                printLog(error.localizedDescription)
            }
        }
    }

    public func updatePurchasedIdentifier(_ purchaseDetail: PurchaseDetails) async {
        let jsonString = encodeToJSON(purchaseDetail)
        await storeKitCallback.callback(subject: "OnPurchaseSucceeded", payload: jsonString, entitlementStatus: 0)
    }

    public func revokePurchase(_ purchaseDetail: PurchaseDetails) async {
        let jsonString = encodeToJSON(purchaseDetail)
        await storeKitCallback.callback(subject: "OnEntitlementRevoked", payload: jsonString, entitlementStatus: 0)
    }

    /**
     Iterate through any transactions that don't come from a direct call to `purchase()` because transactions can appear unexpectedly. This function will deliver unfinished transactions.
     */
    private func listenForTransactions() -> Task<Void, Error> {
        return Task.detached {
            for await result in Transaction.updates {
                do {
                    let transaction = try self.checkVerified(result)

                    if let _ = transaction.revocationDate {
                        // Remove access to the product identified by transaction.productID.
                        // Transaction.revocationReason provides details about
                        // the revoked transaction.
                        await self.finishRevokedTransaction(transaction, result)
                    } else if let expirationDate = transaction.expirationDate, expirationDate < Date() {
                        // This subscription is expired, finish it silently.
                        await self.finishExpiredTransaction(transaction, result)
                    } else if transaction.isUpgraded {
                        // Do nothing, there is an active transaction
                        // for a higher level of service.
                        await self.finishExpiredTransaction(transaction, result)
                    } else {
                        // Provide access to the product identified by
                        // transaction.productID.
                        await PurchasedTransactions.shared.keep(transaction)
                        let purchaseDetails = await self.createPurchaseDetails(from: result)
                        await self.updatePurchasedIdentifier(purchaseDetails)
                    }
                } catch {
                    // StoreKit has a transaction that fails verification. Don't deliver content to the user.
                    printLog("Transaction failed verification.")
                }
            }
        }
    }

    public func finishExpiredTransaction(_ transaction: Transaction, _ verificationResult: VerificationResult<Transaction>) async {
        let purchaseDetails = await createPurchaseDetails(from: verificationResult)
        let jsonString = encodeToJSON(purchaseDetails)
        await storeKitCallback.callback(subject: "OnPurchaseExpired", payload: jsonString, entitlementStatus: 0)
        StoreKitManager.instance.recordTransactionForAttribution(purchaseDetails)
        await transaction.finish()
    }

    public func finishRevokedTransaction(_ transaction: Transaction, _ verificationResult: VerificationResult<Transaction>) async {
        let purchaseDetails = await createPurchaseDetails(from: verificationResult)
        await revokePurchase(purchaseDetails)
        await transaction.finish()
    }
}
