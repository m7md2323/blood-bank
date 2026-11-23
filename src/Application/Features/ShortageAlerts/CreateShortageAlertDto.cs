namespace Application.Features.ShortageAlerts;

public record CreateShortageAlertDto
(
    string BloodType,
    int RequiredUnits,
    double RadiusKm,
    string UrgencyLevel,
    string Title,
    string Message
);