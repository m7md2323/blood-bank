using System.Security.Claims;
using Application.Features.Donors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common;

namespace Web.Controllers;

[Authorize]
[Route("api/donors")]
[ApiController]
public class DonorsController : ControllerBase
{
    private readonly IDonorService _donorService;

    public DonorsController(IDonorService donorService)
    {
        _donorService = donorService;
    }

    [HttpGet("profile")]
    [ProducesResponseType(typeof(DonorProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DonorProfileDto>> GetDonorProfileInfo(CancellationToken ct)
    {
        var userIdAsString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdAsString, out var userId))
            return Unauthorized(new { Message = "Invalid or missing user identity." });

        var response = await _donorService.GetDonorProfile(userId,ct);
        return response.ErrorType switch
        {
            ErrorType.None => Ok(response.Value),
            ErrorType.NotFound => NotFound(new { Message = response.ErrorMessage }),
            ErrorType.Unauthorized => Forbid(),
            ErrorType.Conflict => Conflict(new { Message = response.ErrorMessage }),
            _ => BadRequest(new { Message = response.ErrorMessage })
        };
    }

    [HttpPut("profile")]
    [ProducesResponseType(typeof(DonorProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DonorProfileDto>> UpdateDonorProfile(
        [FromBody] UpdateDonorProfileDto dto,
        CancellationToken ct)
    {
        var userIdAsString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdAsString, out var userId))
            return Unauthorized(new { Message = "Invalid or missing user identity." });

        var response = await _donorService.UpdateDonorProfileAsync(userId, dto, ct);
        return response.ErrorType switch
        {
            ErrorType.None => Ok(response.Value),
            ErrorType.NotFound => NotFound(new { Message = response.ErrorMessage }),
            ErrorType.Unauthorized => Forbid(),
            ErrorType.Conflict => Conflict(new { Message = response.ErrorMessage }),
            _ => BadRequest(new { Message = response.ErrorMessage })
        };
    }

    [HttpGet("wallet")]
    [ProducesResponseType(typeof(DonorWalletInfoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DonorWalletInfoDto>> GetDonorWalletInfo(CancellationToken ct)
    {
        var userIdAsString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdAsString, out var userId))
            return Unauthorized(new { Message = "Invalid or missing user identity." });

        var response = await _donorService.GetDonorWalletInfo(userId,ct);
        return response.ErrorType switch
        {
            ErrorType.None => Ok(response.Value),
            ErrorType.NotFound => NotFound(new { Message = response.ErrorMessage }),
            ErrorType.Unauthorized => Forbid(),
            ErrorType.Conflict => Conflict(new { Message = response.ErrorMessage }),
            _ => BadRequest(new { Message = response.ErrorMessage })
        };
    }
}