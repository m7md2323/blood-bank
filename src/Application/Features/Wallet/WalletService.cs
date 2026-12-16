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
            return Result<bool>.Failure("Your blood units balance is in negative!!");

        if (sender.BloodUnitsBalance < dto.UnitsCount)
            return Result<bool>.Failure("Your blood units balance is not enough");

        sender.AdjustBloodBalance((int)-dto.UnitsCount);
        recipient.AdjustBloodBalance((int)dto.UnitsCount);

        var transaction = new WalletTransaction
        {
            UserId = sender.Id,
            ReceiverId = recipient.Id,
            Amount = (int)dto.UnitsCount,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _unitOfWork.WalletTransactions.AddAsync(transaction, ct);
        await _unitOfWork.SaveChangesAsync();
        
        return Result<bool>.Success(true);
    }
}