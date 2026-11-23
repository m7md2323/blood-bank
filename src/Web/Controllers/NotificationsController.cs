using System.Security.Claims;
using Application.Features.ShortageAlerts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[Authorize]
[Route("api/notifications")]
[ApiController]
public class NotificationsController : ControllerBase
{
    private readonly IShortageAlertService _shortageAlertService;

    public NotificationsController(IShortageAlertService shortageAlertService)
    {
        _shortageAlertService = shortageAlertService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<NotificationResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<NotificationResponseDto>>> GetUserNotifications(CancellationToken ct)
    {
        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(rawUserId) || !Guid.TryParse(rawUserId, out var userId))
        {
            return Unauthorized(new { message = "Invalid or missing user identity." });
        }

        var result = await _shortageAlertService.GetUserNotificationsAsync(userId, ct);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(result.Value);
    }

    [HttpPatch("{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkNotificationAsRead(Guid id, CancellationToken ct)
    {
        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(rawUserId) || !Guid.TryParse(rawUserId, out var userId))
        {
            return Unauthorized(new { message = "Invalid or missing user identity." });
        }

        var result = await _shortageAlertService.MarkNotificationAsReadAsync(userId, id, ct);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return NoContent();
    }
}