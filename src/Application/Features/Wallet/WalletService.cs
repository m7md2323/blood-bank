using Domain.Entities;
using Domain.Interfaces;
using Domain.Specifications;
using Domain.Enums;
using Application.Common;

namespace Application.Features.Wallet;


public class WalletService : IWalletService
{
    private readonly IUnitOfWork _unitOfWork;
    public WalletService(IUnitOfWork unitOfWork){
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<UserCreditResponseDto>> GetUserCreditAsync(Guid userId, CancellationToken ct)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);

        if (user == null)
            return Result<UserCreditResponseDto>.NotFound($"User with Id: {userId} was not found");


        return Result<UserCreditResponseDto>.Success(new UserCreditResponseDto (user.BloodUnitsBalance));
    }
    public async Task<Result<bool>> TransferCreditsAsync(Guid userId, TransferBloodUnitsDto dto, CancellationToken ct)
    {
        var sender = await _unitOfWork.Users.GetByIdAsync(userId);
        var recipient = await _unitOfWork.Users.GetByIdAsync(dto.RecipientUserId);

        if(sender == null || recipient == null)
            return Result<bool>.NotFound("Sender or Recipient not found");

        if (userId == dto.RecipientUserId)
            return Result<bool>.Conflict("You can't transfer credits to your self");
        
        if(dto.UnitsCount <= 0)
            return Result<bool>.Failure("Your blood units balance is zero or insufficient");

        if (sender.BloodUnitsBalance < dto.UnitsCount)
            return Result<bool>.Failure("Your blood units balance is not enough");

        sender.AdjustBloodBalance((int)-dto.UnitsCount);
        recipient.AdjustBloodBalance((int)dto.UnitsCount);

        var transaction = new WalletTransaction
        {
            UserId = sender.Id,
            ReceiverId = recipient.Id,
            Amount = (int)dto.UnitsCount,
            TransactionType = WalletTransactionType.PeerTransfer,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _unitOfWork.WalletTransactions.AddAsync(transaction, ct);
        await _unitOfWork.SaveChangesAsync();
        
        return Result<bool>.Success(true);
    }
    public async Task<Result<RedeemCreditsResponseDto>> RedeemCreditsAsync(Guid userId, RedeemBloodCreditsDto dto, CancellationToken ct)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return Result<RedeemCreditsResponseDto>.NotFound($"User with Id: {userId} was not found");

        if(dto.UnitsCount <= 0)
            return Result<RedeemCreditsResponseDto>.Failure("Your blood units balance is zero or insufficient");

        if (user.BloodUnitsBalance < dto.UnitsCount)
            return Result<RedeemCreditsResponseDto>.Failure("Your blood units balance is not enough");

        var hospital = await _unitOfWork.Hospitals.GetByIdAsync(dto.HospitalId);
        if (hospital == null)
            return Result<RedeemCreditsResponseDto>.NotFound($"Hospital with Id: {dto.HospitalId} was not found");

        if (dto.BloodRequestId.HasValue)
        {
            var bloodRequest = await _unitOfWork.BloodRequests.GetByIdAsync(dto.BloodRequestId.Value);

            if (bloodRequest is null || bloodRequest.HospitalId != dto.HospitalId)
                return Result<RedeemCreditsResponseDto>.Failure("Blood request does not match the specified hospital.");
        }

        user.AdjustBloodBalance(-dto.UnitsCount);

        var transaction = new WalletTransaction
        {
            UserId = user.Id,
            HospitalId = hospital.Id,
            Amount = -dto.UnitsCount,
            CreatedAtUtc = DateTime.UtcNow,
            TransactionType = WalletTransactionType.EmergencyRedemption,
        };

        await _unitOfWork.WalletTransactions.AddAsync(transaction, ct);
        await _unitOfWork.SaveChangesAsync();

        var response = new RedeemCreditsResponseDto(
            transaction.Id,
            dto.UnitsCount,
            user.BloodUnitsBalance,
            hospital.Id,
            hospital.Name,
            transaction.CreatedAtUtc
        );

        var Notification = new Notification
        {
            RecipientHospitalId = hospital.Id,
            RecipientUserId = user.Id,
            Title = "Blood Units Redeemed",
            Message = $"You have successfully redeemed {dto.UnitsCount} blood units at {hospital.Name}. Your remaining balance is {user.BloodUnitsBalance} units.",
            CreatedAtUtc = DateTime.UtcNow
        };

        await _unitOfWork.Notifications.AddAsync(Notification, ct);
        await _unitOfWork.SaveChangesAsync();

        return Result<RedeemCreditsResponseDto>.Success(response);
    }
}