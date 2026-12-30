using Domain.Enums;
namespace Application.Features.Donors;

public record DonationHistory(
    DateTime Date,
    string Location,
    DonationStatus DonationStatus,
    double Units
);