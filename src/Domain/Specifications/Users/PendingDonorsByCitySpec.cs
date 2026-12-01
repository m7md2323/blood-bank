using Domain.Entities;
using Domain.Enums;

namespace Domain.Specifications.Users;

public class PendingDonorsByCitySpec : BaseSpecification<User>
{
    public PendingDonorsByCitySpec(string city)
        : base(user => user.Status == UserStatus.PendingVerification &&
            user.Location.City.ToLower() == city.ToLower())
    {
    }
}
