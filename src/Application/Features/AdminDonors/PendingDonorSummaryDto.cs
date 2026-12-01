namespace Application.Features.AdminDonors;

public record PendingDonorSummaryDto(
    Guid Id,
    string NationalNumber,
    string FullName,
    string PhoneNumber,
    string City,
    DateTime RegisteredAtUtc
);
