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
    [HttpGet("wallet")]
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