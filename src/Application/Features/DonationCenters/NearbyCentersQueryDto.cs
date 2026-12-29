namespace Application.Features.DonationCenters;

public record NearbyCentersQueryDto(double Latitude, double Longitude, double RadiusKm = 25);