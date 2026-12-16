using Domain.Entities;
using Domain.Enums;

namespace Domain.Specifications.WalletTransactions;

public class WalletTransactionByDonorIdSpec : BaseSpecification<WalletTransaction>
{
    public WalletTransactionByDonorIdSpec(Guid donorId)
        : base(t => t.UserId == donorId)
    {
        ApplyOrderBy(t => t.CreatedAtUtc);
    }
}
