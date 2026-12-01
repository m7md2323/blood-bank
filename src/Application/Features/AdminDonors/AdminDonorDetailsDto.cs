using Application.Features.Donations;

namespace Application.Features.AdminDonors;

public record AdminDonorDetailsDto(
    Guid Id,
    string NationalNumber,
    string FullName,
    string Email,
    string PhoneNumber,
    string BloodType,
    string Status,
    DateTime DateOfBirth,
    int BloodUnitsBalance,
    bool IsEligible,
    DateTime? LastDonationDate,
    DateTime? NextEligibleDate,
    IReadOnlyList<VisitResponse> DonationHistory
);
