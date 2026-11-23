using System.Linq.Expressions;
using Domain.Entities;
using Domain.Enums;
using NetTopologySuite.Geometries;

namespace Domain.Specifications.ShortageAlerts;

public sealed class EligibleDonorsByProximitySpec : BaseSpecification<User>
{
    public Point CenterPoint { get; }
    public double RadiusInMeters { get; }
    public IReadOnlyCollection<BloodType> CompatibleBloodTypes { get; }

    public EligibleDonorsByProximitySpec(
        Point centerPoint,
        double radiusInMeters,
        IEnumerable<BloodType> compatibleBloodTypes)
        : base(BuildCriteria(centerPoint, radiusInMeters, compatibleBloodTypes))
    {
        ArgumentNullException.ThrowIfNull(centerPoint);
        ArgumentNullException.ThrowIfNull(compatibleBloodTypes);

        if (radiusInMeters <= 0)
            throw new ArgumentOutOfRangeException(nameof(radiusInMeters), "Radius must be strictly greater than zero.");

        var allowedTypes = compatibleBloodTypes.Distinct().ToList();
        if (allowedTypes.Count == 0)
            throw new ArgumentException("At least one compatible blood type is required.", nameof(compatibleBloodTypes));

        CenterPoint = centerPoint;
        RadiusInMeters = radiusInMeters;
        CompatibleBloodTypes = allowedTypes.AsReadOnly();
    }

    private static Expression<Func<User, bool>> BuildCriteria(
        Point centerPoint,
        double radiusInMeters,
        IEnumerable<BloodType> compatibleBloodTypes)
    {
        var allowedTypes = compatibleBloodTypes.Distinct().ToList();
        var threeMonthsAgo = DateTime.UtcNow.AddMonths(-3);

        return user =>
            user.Status == UserStatus.ActiveDonor &&
            allowedTypes.Contains(user.BloodType) &&
            (user.Location != null &&
            user.Location.Coordinates != null &&
            user.Location.Coordinates.Distance(centerPoint) <= radiusInMeters);
    }
}