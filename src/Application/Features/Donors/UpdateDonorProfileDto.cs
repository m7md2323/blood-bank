namespace Application.Features.Donors;
public record UpdateDonorProfileDto(string FullName, string Email, string PhoneNumber, string? City,
                                     double? Latitude, double? Longitude);