using Domain.Entities;
using Domain.Enums;

namespace Domain.Specifications.Users;

public class DonorsSearchSpec : BaseSpecification<User>
{
    public DonorsSearchSpec(string? query, BloodType? bloodType, UserStatus? status, string? city, int pageNumber, int pageSize)
        : base(user =>
            user.Status != UserStatus.PendingVerification &&
            (string.IsNullOrEmpty(query) || user.NationalNumber.Contains(query) || user.FullName.ToLower().Contains(query.ToLower())) &&
            (!bloodType.HasValue || user.BloodType == bloodType.Value) &&
            (!status.HasValue || user.Status == status.Value) &&
            (string.IsNullOrEmpty(city) || user.Location.City.ToLower() == city.ToLower()))
    {
        ApplyOrderBy(user => user.Id);
        ApplyPaging((pageNumber - 1) * pageSize, pageSize);
    }
}
