using Domain.Entities;

namespace Domain.Specifications.DonationCenters;

public sealed class BloodBanksByCitySpec : BaseSpecification<BloodBank>
{
    public string City { get; }

    public BloodBanksByCitySpec(string city)
        : base(bank =>
            !string.IsNullOrWhiteSpace(bank.Location.City) &&
            bank.Location.City.ToLower() == city.Trim().ToLower())
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null, empty, or whitespace.", nameof(city));

        City = city.Trim();
        ApplyOrderBy(bank => bank.Name);
    }
}