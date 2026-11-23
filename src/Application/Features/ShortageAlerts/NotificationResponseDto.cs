namespace Application.Features.ShortageAlerts;

public record NotificationResponseDto
(
    Guid Id,
    string Title,
    string Message,
    string Type,
    DateTime CreatedAtUtc,
    bool IsRead
);