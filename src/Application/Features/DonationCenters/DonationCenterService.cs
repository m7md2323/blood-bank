using Application.Common;
using Domain.Interfaces;
using Domain.Specifications.DonationCenters;
using NetTopologySuite.Geometries;

namespace Application.Features.DonationCenters;

public class DonationCenterService(IUnitOfWork unitOfWork) : IDonationCenterService
{
    public async Task<Result<IReadOnlyList<DonationCenterDto>>> GetAllCentersAsync(
        string? city, CancellationToken ct = default)
    {
        var normalizedCity = string.IsNullOrWhiteSpace(city) ? null : city.Trim();

        var bloodBanks = normalizedCity is null
            ? await unitOfWork.BloodBanks.GetAllAsync()
            : await unitOfWork.BloodBanks.ListAsync(new BloodBanksByCitySpec(normalizedCity), ct);

        var hospitals = await unitOfWork.Hospitals.GetAllAsync();

        var centers = new List<DonationCenterDto>();

        foreach (var b in bloodBanks)
        {
            var loc = b.Location.Coordinates;
            centers.Add(new(b.Id, b.Name, "BloodBank", b.Location.City,
                loc.Y, loc.X, b.Email, null, null));
        }

        foreach (var h in hospitals)
        {
            if (normalizedCity is not null &&
                !string.Equals(h.Location.City, normalizedCity, StringComparison.OrdinalIgnoreCase))
                continue;

            var loc = h.Location.Coordinates;
            centers.Add(new(h.Id, h.Name, "Hospital", h.Location.City,
                loc.Y, loc.X, h.Email, h.PhoneNumber, null));
        }

        return Result<IReadOnlyList<DonationCenterDto>>.Success(
            centers.OrderBy(c => c.Name).ToList());
    }

    public async Task<Result<IReadOnlyList<DonationCenterDto>>> GetNearbyCentersAsync(
        NearbyCentersQueryDto query, CancellationToken ct = default)
    {
        if (query.Latitude is < -90 or > 90)
            return Result<IReadOnlyList<DonationCenterDto>>.Failure("Latitude must be between -90 and 90.");
        if (query.Longitude is < -180 or > 180)
            return Result<IReadOnlyList<DonationCenterDto>>.Failure("Longitude must be between -180 and 180.");
        if (query.RadiusKm <= 0 || query.RadiusKm > 500)
            return Result<IReadOnlyList<DonationCenterDto>>.Failure($"RadiusKm must be between 0 and 500.");

        var userPoint = new Point(query.Longitude, query.Latitude) { SRID = 4326 };
        var radiusMeters = query.RadiusKm * 1000;

        var bloodBanks = await unitOfWork.BloodBanks.ListAsync(
            new NearbyBloodBanksSpec(userPoint, radiusMeters), ct);
        var hospitals = await unitOfWork.Hospitals.GetAllAsync();

        var results = new List<DonationCenterDto>();

        foreach (var b in bloodBanks)
        {
            if (b.Location is null) continue;
            var distKm = b.Location.Coordinates.Distance(userPoint) / 1000.0;
            if (distKm <= query.RadiusKm)
            {
                results.Add(new(b.Id, b.Name, "BloodBank", b.Location.City,
                    b.Location.Coordinates.Y, b.Location.Coordinates.X, b.Email, null, Math.Round(distKm, 2)));
            }
        }

        foreach (var h in hospitals)
        {
            if (h.Location is null) continue;
            var distKm = h.Location.Coordinates.Distance(userPoint) / 1000.0;
            if (distKm <= query.RadiusKm)
            {
                results.Add(new(h.Id, h.Name, "Hospital", h.Location.City,
                    h.Location.Coordinates.Y, h.Location.Coordinates.X, h.Email, h.PhoneNumber, Math.Round(distKm, 2)));
            }
        }

        return Result<IReadOnlyList<DonationCenterDto>>.Success(
            results.OrderBy(c => c.DistanceKm).ToList());
    }

    public async Task<Result<DonationCenterDetailsDto>> GetCenterByIdAsync(
        Guid centerId, CancellationToken ct = default)
    {
        var bank = await unitOfWork.BloodBanks.GetByIdAsync(centerId);
        
        if (bank is not null)
        {
            var loc = bank.Location.Coordinates;

            return Result<DonationCenterDetailsDto>.Success(new(
                bank.Id, bank.Name, "BloodBank", bank.Location.City,
                loc.Y, loc.X, bank.Email, null, 0));
        }

        var hospital = await unitOfWork.Hospitals.GetByIdAsync(centerId);

        if (hospital is not null)
        {
            var loc = hospital.Location.Coordinates;

            return Result<DonationCenterDetailsDto>.Success(new(
                hospital.Id, hospital.Name, "Hospital", hospital.Location.City,
                loc.Y, loc.X, hospital.Email, hospital.PhoneNumber, 0));
        }

        return Result<DonationCenterDetailsDto>.NotFound($"Center '{centerId}' not found.");
    }
}