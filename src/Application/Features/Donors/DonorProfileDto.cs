using Domain.Enums;

namespace Application.Features.Donors;


public record DonorProfileDto(
    string FullName,
    double BloodUnitsBalance,
    string Email,
    string BloodType,
    string NationalNumber,
    string PhoneNumber,
    IReadOnlyList<DonationHistory> DonationHistory
);