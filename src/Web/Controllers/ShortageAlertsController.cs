using System.Security.Claims;
using Application.Features.ShortageAlerts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[Authorize(Roles = "HospitalAdmin,BloodBankAdmin")]
[Route("api/alerts/shortage")]
[ApiController]
public class ShortageAlertsController : ControllerBase
{
    private readonly IShortageAlertService _shortageAlertService;

    public ShortageAlertsController(IShortageAlertService shortageAlertService)
    {
        _shortageAlertService = shortageAlertService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ShortageAlertResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ShortageAlertResponseDto>> BroadcastShortageAlert(
        [FromBody] CreateShortageAlertDto dto,
        CancellationToken ct)
    {
        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(rawUserId) || !Guid.TryParse(rawUserId, out var staffId))
        {
            return Unauthorized(new { message = "Invalid or missing user identity." });
        }

        var result = await _shortageAlertService.BroadcastShortageAlertAsync(staffId, dto, ct);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage});
        }

        return Ok(result.Value);
    }
}