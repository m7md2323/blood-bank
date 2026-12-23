using Application.Common;


namespace Application.Features.Wallet;

public interface IWalletService
{
    Task<Result<UserCreditResponseDto>> GetUserCreditAsync(Guid userId, CancellationToken ct);
    Task<Result<bool>> TransferCreditsAsync(Guid userId, TransferBloodUnitsDto dto, CancellationToken ct);
    Task<Result<RedeemCreditsResponseDto>> RedeemCreditsAsync(Guid userId, RedeemBloodCreditsDto dto,CancellationToken ct);
}