using Application.Common;
using Application.Features.AdminDonors;
using Application.Features.Donations;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Specifications;
using NSubstitute;
using Tests.UnitTests.Common;

namespace UnitTests.Domain;

public class AdminDonorServiceTests
{
    [Fact]
    public async Task GetDonorDetails_RejectsHospitalAdmin()
    {
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var visits = Substitute.For<IDonationService>();
        var user = HelperMetods.CreateTestUser();
        var staff = User.Create("123", "Staff", Gender.Male, "staff@example.com", "123",
            DateTime.UtcNow.AddYears(-30), "password", user.Location, role: UserRole.HospitalAdmin);
        unitOfWork.Users.GetByIdAsync(staff.Id).Returns(staff);
        var service = new AdminDonorService(unitOfWork, visits);

        var result = await service.GetDonorDetailsAsync(staff.Id, user.Id, default);

        Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
        await unitOfWork.Users.DidNotReceive().GetByIdAsync(user.Id);
    }

    [Fact]
    public async Task GetDonorDetails_UsesLastWholeBloodDonationForEligibility()
    {
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var visits = Substitute.For<IDonationService>();
        var donor = HelperMetods.CreateTestUser();
        donor.VerifyDonor(BloodType.OPositive);
        var staff = User.Create("123", "Staff", Gender.Male, "staff@example.com", "123",
            DateTime.UtcNow.AddYears(-30), "password", donor.Location, role: UserRole.BloodBankAdmin);
        var date = DateTime.UtcNow.AddDays(-30);
        var wholeBlood = HelperMetods.CreateTestBloodUnit(componentType: ComponentType.WholeBlood, collectionDate: date);
        var platelets = HelperMetods.CreateTestBloodUnit(componentType: ComponentType.Platelets, collectionDate: date.AddDays(10));
        unitOfWork.Users.GetByIdAsync(staff.Id).Returns(staff);
        unitOfWork.Users.GetByIdAsync(donor.Id).Returns(donor);
        unitOfWork.BloodUnits.ListAsync(Arg.Any<ISpecification<BloodUnit>>(), Arg.Any<CancellationToken>())
            .Returns(new List<BloodUnit> { wholeBlood, platelets });
        visits.GetUserVisitsAsync(donor.Id, Arg.Any<CancellationToken>()).Returns(new List<VisitResponse>());
        var service = new AdminDonorService(unitOfWork, visits);

        var result = await service.GetDonorDetailsAsync(staff.Id, donor.Id, default);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value!.IsEligible);
        Assert.Equal(date.AddDays(90), result.Value.NextEligibleDate);
        Assert.Equal(date.AddDays(10), result.Value.LastDonationDate);
    }
}
