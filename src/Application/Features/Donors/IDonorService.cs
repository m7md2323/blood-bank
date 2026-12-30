using Application.Common;

namespace Application.Features.Donors;

public interface IDonorService
 {
    // Get Donor Profile
    // Get Wallet Info
    Task<Result<DonorProfileDto>> GetDonorProfile(Guid donorId,CancellationToken ct);
    Task<Result<DonorWalletInfoDto>> GetDonorWalletInfo(Guid donorId,CancellationToken ct);
    Task<Result<UpdateDonorProfileDto>> UpdateDonorProfileAsync(Guid donorId, UpdateDonorProfileDto dto, CancellationToken ct);
}