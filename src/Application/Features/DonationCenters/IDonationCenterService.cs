using Application.Common;

namespace Application.Features.DonationCenters;

public interface IDonationCenterService
{
    Task<Result<IReadOnlyList<DonationCenterDto>>> GetAllCentersAsync(string? city, CancellationToken ct = default);

    Task<Result<IReadOnlyList<DonationCenterDto>>> GetNearbyCentersAsync(NearbyCentersQueryDto query, CancellationToken ct = default);

    Task<Result<DonationCenterDetailsDto>> GetCenterByIdAsync(Guid centerId, CancellationToken ct = default);
}