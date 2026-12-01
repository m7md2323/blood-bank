namespace Application.Features.AdminDonors;

public record DonorVerificationResultDto(
    Guid DonorId,
    string FullName,
    string Status,
    string ConfirmedBloodType,
    DateTime VerifiedAtUtc
);
