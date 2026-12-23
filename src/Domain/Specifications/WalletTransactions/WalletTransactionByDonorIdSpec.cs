using Domain.Entities;
using Domain.Enums;

namespace Domain.Specifications.WalletTransactions;

public sealed class WalletTransactionByDonorIdSpec : BaseSpecification<WalletTransaction>
{
    public WalletTransactionByDonorIdSpec(Guid donorId)
        : base(tx => tx.UserId == donorId &&
            (tx.TransactionType == WalletTransactionType.PeerTransfer ||
             tx.TransactionType == WalletTransactionType.EmergencyRedemption ||
             tx.TransactionType == WalletTransactionType.DonationReward))
    {
        ApplyOrderByDescending(tx => tx.CreatedAtUtc);
    }
}
