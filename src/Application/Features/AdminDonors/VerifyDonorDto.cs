namespace Application.Features.AdminDonors;

public record VerifyDonorDto(
    string ConfirmedBloodType,
    bool IsApproved,
    string? DeferralReason,
    DateTime? DeferralUntilUtc,
    string? MedicalNotes
);
