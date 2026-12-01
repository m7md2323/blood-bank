using Application.Common;
using Application.Features.Donations;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Specifications;
using Domain.Specifications.Users;

namespace Application.Features.AdminDonors;

public class AdminDonorService : IAdminDonorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDonationService _donationService;

    public AdminDonorService(IUnitOfWork unitOfWork, IDonationService donationService)
    {
        _unitOfWork = unitOfWork;
        _donationService = donationService;
    }

    public async Task<Result<IReadOnlyList<PendingDonorSummaryDto>>> GetPendingDonorsAsync(Guid staffId, CancellationToken ct)
    {
        var staff = await _unitOfWork.Users.GetByIdAsync(staffId);
        if (staff == null || staff.IsDeleted || !staff.CanDeferDonors())
            return Result<IReadOnlyList<PendingDonorSummaryDto>>.Unauthorized("Access denied.");

        if (staff.BloodBankId == null)
            return Result<IReadOnlyList<PendingDonorSummaryDto>>.Failure("Staff member is not assigned to a blood bank.");

        var bloodBank = await _unitOfWork.BloodBanks.GetByIdAsync(staff.BloodBankId.Value);
        if (bloodBank == null)
            return Result<IReadOnlyList<PendingDonorSummaryDto>>.NotFound("Blood bank not found.");

        var donors = await _unitOfWork.Users.ListAsync(new PendingDonorsByCitySpec(bloodBank.Location.City), ct);
        var result = donors.Select(donor => new PendingDonorSummaryDto(
            donor.Id, donor.NationalNumber, donor.FullName, donor.PhoneNumber,
            donor.Location.City, donor.CreatedAtUtc)).ToList();
        return Result<IReadOnlyList<PendingDonorSummaryDto>>.Success(result);
    }

    public async Task<Result<DonorVerificationResultDto>> VerifyDonorAsync(Guid staffId, Guid donorId, VerifyDonorDto dto, CancellationToken ct)
    {
        var staff = await _unitOfWork.Users.GetByIdAsync(staffId);
        if (staff == null || staff.IsDeleted || !staff.CanDeferDonors())
            return Result<DonorVerificationResultDto>.Unauthorized("Access denied.");

        var donor = await _unitOfWork.Users.GetByIdAsync(donorId);
        if (donor == null || donor.IsDeleted)
            return Result<DonorVerificationResultDto>.NotFound("Donor not found.");
        if (donor.Status != UserStatus.PendingVerification)
            return Result<DonorVerificationResultDto>.Conflict("Donor is not pending verification.");
        if (!Enum.TryParse<BloodType>(dto.ConfirmedBloodType, true, out var bloodType) || !Enum.IsDefined(bloodType))
            return Result<DonorVerificationResultDto>.Failure("Invalid blood type.");

        if (dto.IsApproved)
            donor.VerifyDonor(bloodType);
        else
        {
            if (string.IsNullOrWhiteSpace(dto.DeferralReason))
                return Result<DonorVerificationResultDto>.Failure("A deferral reason is required.");
            donor.DeferDonor(dto.DeferralReason, dto.DeferralUntilUtc);
        }

        await _unitOfWork.SaveChangesAsync();
        return Result<DonorVerificationResultDto>.Success(new DonorVerificationResultDto(
            donor.Id, donor.FullName, donor.Status.ToString(), bloodType.ToString(), DateTime.UtcNow));
    }

    public async Task<Result<IReadOnlyList<AdminDonorDetailsDto>>> SearchDonorsAsync(Guid staffId, AdminDonorSearchQueryDto query, CancellationToken ct)
    {
        var staff = await _unitOfWork.Users.GetByIdAsync(staffId);
        if (staff == null || staff.IsDeleted || !staff.CanDeferDonors())
            return Result<IReadOnlyList<AdminDonorDetailsDto>>.Unauthorized("Access denied.");

        BloodType? bloodType = null;
        if (!string.IsNullOrWhiteSpace(query.BloodType))
        {
            if (!Enum.TryParse<BloodType>(query.BloodType, true, out var parsedBloodType) || !Enum.IsDefined(parsedBloodType))
                return Result<IReadOnlyList<AdminDonorDetailsDto>>.Failure("Invalid blood type.");
            bloodType = parsedBloodType;
        }

        UserStatus? status = null;
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            if (!Enum.TryParse<UserStatus>(query.Status, true, out var parsedStatus) || !Enum.IsDefined(parsedStatus))
                return Result<IReadOnlyList<AdminDonorDetailsDto>>.Failure("Invalid status.");
            status = parsedStatus;
        }

        if (query.PageNumber < 1 || query.PageSize < 1 || (long)(query.PageNumber - 1) * query.PageSize > int.MaxValue)
            return Result<IReadOnlyList<AdminDonorDetailsDto>>.Failure("Invalid page number or page size.");

        var donors = await _unitOfWork.Users.ListAsync(new DonorsSearchSpec(
            query.Query, bloodType, status, query.City, query.PageNumber, query.PageSize), ct);
        var result = new List<AdminDonorDetailsDto>();
        foreach (var donor in donors)
            result.Add(await CreateDetailsAsync(donor, ct));
        return Result<IReadOnlyList<AdminDonorDetailsDto>>.Success(result);
    }

    public async Task<Result<AdminDonorDetailsDto>> GetDonorDetailsAsync(Guid staffId, Guid donorId, CancellationToken ct)
    {
        var staff = await _unitOfWork.Users.GetByIdAsync(staffId);
        if (staff == null || staff.IsDeleted || !staff.CanDeferDonors())
            return Result<AdminDonorDetailsDto>.Unauthorized("Access denied.");

        var donor = await _unitOfWork.Users.GetByIdAsync(donorId);
        if (donor == null || donor.IsDeleted)
            return Result<AdminDonorDetailsDto>.NotFound("Donor not found.");

        return Result<AdminDonorDetailsDto>.Success(await CreateDetailsAsync(donor, ct));
    }

    private async Task<AdminDonorDetailsDto> CreateDetailsAsync(User donor, CancellationToken ct)
    {
        var units = await _unitOfWork.BloodUnits.ListAsync(new BloodUnitsByDonorSpec(donor.Id), ct);
        var lastDonation = units.Select(unit => (DateTime?)unit.CollectionDate).Max();
        var lastWholeBlood = units.Where(unit => unit.ComponentType == ComponentType.WholeBlood)
            .Select(unit => (DateTime?)unit.CollectionDate).Max();
        var nextEligible = lastWholeBlood?.AddDays(90);
        var eligible = donor.Status == UserStatus.ActiveDonor && (nextEligible == null || nextEligible <= DateTime.UtcNow);
        var history = await _donationService.GetUserVisitsAsync(donor.Id, ct);

        return new AdminDonorDetailsDto(donor.Id, donor.NationalNumber, donor.FullName, donor.Email,
            donor.PhoneNumber, donor.BloodType.ToString(), donor.Status.ToString(), donor.DateOfBirth,
            donor.BloodUnitsBalance, eligible, lastDonation, nextEligible, history);
    }
}
