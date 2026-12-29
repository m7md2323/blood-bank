using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;


public class BloodBank : BaseEntity
{

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public Location Location { get; set; } = null!;

    public ICollection<BloodUnit> StoredUnits { get; set; } = [];
    public ICollection<User> Staff { get; set; } = [];

    public ICollection<BloodRequest> FulfilledRequests { get; set; } = [];


    //Methods
    public bool HasAvailableUnits(BloodType Type, ComponentType Component)
    {
        if (StoredUnits != null)
            return StoredUnits.Any(u => u.BloodType == Type && u.ComponentType == Component &&
            u.Status == BloodUnitStatus.Available && !u.IsExpired());
        else return false;
    }

    public int CountAvailableUnits(BloodType Type, ComponentType Component)
    {
        if (StoredUnits != null)
            return StoredUnits.Count(u => u.BloodType == Type && u.ComponentType == Component && 
            u.Status == BloodUnitStatus.Available && !u.IsExpired());
        else return 0;
    }

    public bool CanFulfill(BloodRequest request)
    {
        if(CountAvailableUnits(request.BloodType, request.ComponentType) >= request.NumberOfUnits)
        {
            FulfilledRequests?.Add(request);
            return true;
        }
        else
            return false;
    }

    public IEnumerable<BloodUnit> GetExpiredUnits()
    {
        return StoredUnits.Where(u => u.ExpirationDate <= DateTime.UtcNow);
    }

    public void MarkExpiredUnits()
    {
        if (StoredUnits != null)
        foreach (BloodUnit Unit in StoredUnits)
            if (Unit.ExpirationDate <= DateTime.UtcNow)
                Unit.Status = BloodUnitStatus.Expired;
    }

    public bool IsStaffMember(Guid UserId)
    {
        return Staff.Any(u => u.Id == UserId);
    }

    public int CountBasedOnStatus(BloodUnitStatus status)
    {
        int counter=0;
        if (StoredUnits != null)
        foreach (BloodUnit Unit in StoredUnits)
            if (Unit.Status == status)
                ++counter;

        return counter;
    }
    // This is no more needed, because we are using the built in package PostGIS from PostgreSQL,
    // and PostGIS provides Distance method.
    // This way will give use better performance.
    /*public double DistanceTo(double TargetLatitude, double TargetLongitude) //AI GENERATED!
    {
        const double EarthRadiusKm = 6371.0;

        // Convert degrees to radians
        double dLat = ToRadians(TargetLatitude - this.Location.Latitude);
        double dLon = ToRadians(TargetLongitude - this.Location.Longitude);

        double originLatRad = ToRadians(this.Location.Latitude);
        double targetLatRad = ToRadians(TargetLatitude);

        // Haversine formula:
        // a = sin²(Δlat/2) + cos(lat1) * cos(lat2) * sin²(Δlon/2)
        // c = 2 * atan2(√a, √(1−a))
        // d = R * c
        double a = Math.Pow(Math.Sin(dLat / 2.0), 2) +
                   Math.Cos(originLatRad) * Math.Cos(targetLatRad) *
                   Math.Pow(Math.Sin(dLon / 2.0), 2);

        double c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));

        return EarthRadiusKm * c;
    }*/
}