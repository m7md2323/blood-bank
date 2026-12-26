namespace Application.Features.Wallet;

public record RedeemBloodCreditsDto(Guid HospitalId, int UnitsCount, Guid? BloodRequestId = null,
                                     string? PatientNationalId = null, string? Notes = null);