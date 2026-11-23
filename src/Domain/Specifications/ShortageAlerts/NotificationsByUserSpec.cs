using Domain.Entities;

namespace Domain.Specifications.ShortageAlerts;

public sealed class NotificationsByUserSpec : BaseSpecification<Notification>
{
    public NotificationsByUserSpec(Guid userId)
        : base(notification => notification.RecipientUserId == userId)
    {
        ApplyOrderByDescending(notification => notification.CreatedAtUtc);
    }
}