using Domain.Entities;
using System.Linq.Expressions;
using Domain.Enums;
using NetTopologySuite.Geometries;

namespace Domain.Specifications.DonationCenters;

public sealed class NearbyBloodBanksSpec : BaseSpecification<BloodBank>
{
    public Point CenterPoint { get; }
    public double RadiusInMeters { get; }

    public NearbyBloodBanksSpec(Point centerPoint, double radiusInMeters)
        : base(bank =>
            bank.Location != null &&
            bank.Location.Coordinates.Distance(centerPoint) <= radiusInMeters)
    {
        ArgumentNullException.ThrowIfNull(centerPoint);

        if (double.IsNaN(radiusInMeters) || double.IsInfinity(radiusInMeters) || radiusInMeters <= 0)
            throw new ArgumentOutOfRangeException(nameof(radiusInMeters), "Radius must be strictly greater than zero.");

        CenterPoint = centerPoint;
        RadiusInMeters = radiusInMeters;

        ApplyOrderBy(bank => bank.Location!.Coordinates.Distance(centerPoint));
    }
}