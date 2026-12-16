using Application.Common;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Specifications;
using Domain.Specifications.WalletTransactions;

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