namespace Application.Features.ShortageAlerts;

public record ShortageAlertResponseDto
(
    Guid AlertId,
    string BloodType,
    int RequiredUnits,
    double RadiusKm,
    int DonorsNotifiedCount,
    DateTime CreatedAtUtc
);