using Application.Common;

namespace Application.Features.ShortageAlerts;

public interface IShortageAlertService
{
    Task<Result<IReadOnlyList<NotificationResponseDto>>> GetUserNotificationsAsync(Guid userId, CancellationToken ct);
    Task<Result<ShortageAlertResponseDto>> BroadcastShortageAlertAsync(Guid staffId, CreateShortageAlertDto dto, CancellationToken ct);
    Task<Result<bool>> MarkNotificationAsReadAsync(Guid userId, Guid notificationId, CancellationToken ct);
}