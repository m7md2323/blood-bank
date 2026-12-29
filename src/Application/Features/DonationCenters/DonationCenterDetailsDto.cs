namespace Application.Features.DonationCenters;

public record DonationCenterDetailsDto(Guid Id, string Name, string CenterType, string City, double Latitude,
                                        double Longitude, string Email, string? PhoneNumber, int ActiveCampaignsCount);