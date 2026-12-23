using Application.Common;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Specifications;
using Domain.Specifications.WalletTransactions;
using Domain.Common;
using Domain.Specifications.Users;

namespace Application.Features.Donors;

public class DonorService:IDonorService {

    private readonly IUnitOfWork _unitOfWork;

    public DonorService(IUnitOfWork unitOfWork){
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<DonorProfileDto>> GetDonorProfile(Guid donorId,CancellationToken ct){
        
        var donor = await _unitOfWork.Users.GetByIdAsync(donorId);

        if (donor == null) {
            return Result<DonorProfileDto>.NotFound($"Donor with id: {donorId} not found.");
        }

        var spec = new DonationsByDonorSpec(donorId);
        spec.Includes.Add(d => d.BloodBank!);
        spec.Includes.Add(d => d.Hospital!);

        var donations = await _unitOfWork.Donations.ListAsync(spec,ct);
        List<DonationHistory> donationsHistory = [];

        foreach (var donation in donations)
        {
            var location = donation.BloodBank?.Name ?? donation.Hospital?.Name ?? "Unknown";
            donationsHistory.Add(new DonationHistory(
                donation.DonationDate,
                location,
                donation.DonationStatus,
                donation.DonatedUnits.Count
            ));
        }
        var donorProfileDto = new DonorProfileDto(
            donor.FullName,
            donor.BloodUnitsBalance,
            donor.Email,
            ConvertBloodTypeToString(donor.BloodType),
            donor.NationalNumber,
            donor.PhoneNumber,
            donationsHistory
        );

        return Result<DonorProfileDto>.Success(donorProfileDto);
    }
    public async Task<Result<DonorWalletInfoDto>> GetDonorWalletInfo(Guid donorId,CancellationToken ct){
        var donor = await _unitOfWork.Users.GetByIdAsync(donorId);
        if (donor == null)
        {
            return Result<DonorWalletInfoDto>.NotFound($"Donor with id: {donorId} not found.");
        }

        var walletTransSpec = new WalletTransactionByDonorIdSpec(donorId);
        var walletTransactions = await _unitOfWork.WalletTransactions.ListAsync(walletTransSpec,ct);

        walletTransactions ??= [];

        var walletInfoDto = new DonorWalletInfoDto(
            donor.NationalNumber,
            donor.BloodUnitsBalance,
            walletTransactions
        );

        return Result<DonorWalletInfoDto>.Success(walletInfoDto);
    }

    public async Task<Result<UpdateDonorProfileDto>> UpdateDonorProfileAsync(Guid donorId, UpdateDonorProfileDto dto, CancellationToken ct)
    {
        var donor = await _unitOfWork.Users.GetByIdAsync(donorId);

        if (donor == null)
            return Result<UpdateDonorProfileDto>.NotFound($"Donor with id: {donorId} not found.");

        if (dto.Email == null || dto.FullName == null || dto.PhoneNumber == null)
            return Result<UpdateDonorProfileDto>.Failure("FullName, Email, and PhoneNumber are required fields.");

        var emailSpec = new UserByEmailSpec(dto.Email);
        var existingUsers = await _unitOfWork.Users.ListAsync(emailSpec, ct);
        
        if (existingUsers.Any(u => u.Id != donorId))
            return Result<UpdateDonorProfileDto>.Conflict("Email is already in use by another account.");

        donor.FullName = dto.FullName;
        donor.Email = dto.Email;
        donor.PhoneNumber = dto.PhoneNumber;

        if (dto.City != null && dto.Latitude.HasValue && dto.Longitude.HasValue)
        {
            if(dto.Latitude < -90 || dto.Latitude > 90 || dto.Longitude < -180 || dto.Longitude > 180)
                return Result<UpdateDonorProfileDto>.Failure("Invalid latitude or longitude values.");
                
            var newLocation = new Location(dto.City, new NetTopologySuite.Geometries.Point(dto.Longitude.Value, dto.Latitude.Value));
            donor.UpdateProfile (dto.FullName, dto.Email, dto.PhoneNumber, newLocation);
        }

        await _unitOfWork.SaveChangesAsync();

        return Result<UpdateDonorProfileDto>.Success(dto);
    }
    private string ConvertBloodTypeToString(BloodType bloodType){

        return bloodType switch
        {
            BloodType.ABNegative => "AB-",
            BloodType.ABPositive => "AB+",
            BloodType.ANegative => "A-",
            BloodType.APositive => "A+",
            BloodType.BNegative => "B-",
            BloodType.BPositive => "B+",
            BloodType.ONegative => "O-",
            BloodType.OPositive => "O+",
            _ => "Type not found",
        };
    }

}