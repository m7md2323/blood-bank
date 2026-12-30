namespace Application.Features.Wallet;

public record RedeemCreditsResponseDto(Guid TransactionId, int RedeemedUnits, int RemainingBalance, Guid HospitalId,
                                         string HospitalName, DateTime RedeemedAtUtc);