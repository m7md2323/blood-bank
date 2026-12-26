

using Domain.Entities;

namespace Application.Features.Donors;

public record DonorWalletInfoDto(
    string NationalID,
    double BloodUnitsBalance,
    IReadOnlyList<WalletTransaction> WalletTransactions
);