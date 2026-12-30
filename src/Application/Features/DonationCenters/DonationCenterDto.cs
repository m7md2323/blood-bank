namespace Application.Features.DonationCenters;

public record DonationCenterDto(Guid Id, string Name, string CenterType, string City, double Latitude,
                                 double Longitude, string Email, string? PhoneNumber, double? DistanceKm);