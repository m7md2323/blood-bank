using Application.Common;

namespace Application.Features.AdminDonors;

public interface IAdminDonorService
{
    Task<Result<IReadOnlyList<PendingDonorSummaryDto>>> GetPendingDonorsAsync(Guid staffId, CancellationToken ct);
    Task<Result<DonorVerificationResultDto>> VerifyDonorAsync(Guid staffId, Guid donorId, VerifyDonorDto dto, CancellationToken ct);
    Task<Result<IReadOnlyList<AdminDonorDetailsDto>>> SearchDonorsAsync(Guid staffId, AdminDonorSearchQueryDto query, CancellationToken ct);
    Task<Result<AdminDonorDetailsDto>> GetDonorDetailsAsync(Guid staffId, Guid donorId, CancellationToken ct);
}
