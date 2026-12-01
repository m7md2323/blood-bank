using System.Security.Claims;
using Application.Common;
using Application.Features.AdminDonors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[Authorize(Roles = "BloodBankAdmin,CentralAdmin")]
[Route("api/bloodbank/donors")]
[ApiController]
public class AdminDonorsController : ControllerBase
{
    private readonly IAdminDonorService _adminDonorService;

    public AdminDonorsController(IAdminDonorService adminDonorService)
    {
        _adminDonorService = adminDonorService;
    }

    [HttpGet("pending")]
    public async Task<ActionResult> GetPendingDonors(CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var staffId))
            return BadRequest(new { Message = "Invalid staff ID." });

        var response = await _adminDonorService.GetPendingDonorsAsync(staffId, ct);
        return response.ErrorType switch
        {
            ErrorType.None => Ok(response.Value),
            ErrorType.NotFound => NotFound(new { Message = response.ErrorMessage }),
            ErrorType.Unauthorized => Forbid(),
            ErrorType.Conflict => Conflict(new { Message = response.ErrorMessage }),
            _ => BadRequest(new { Message = response.ErrorMessage })
        };
    }

    [HttpPost("{id:guid}/verify")]
    public async Task<ActionResult> VerifyDonor(Guid id, [FromBody] VerifyDonorDto dto, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var staffId))
            return BadRequest(new { Message = "Invalid staff ID." });

        var response = await _adminDonorService.VerifyDonorAsync(staffId, id, dto, ct);
        return response.ErrorType switch
        {
            ErrorType.None => Ok(response.Value),
            ErrorType.NotFound => NotFound(new { Message = response.ErrorMessage }),
            ErrorType.Unauthorized => Forbid(),
            ErrorType.Conflict => Conflict(new { Message = response.ErrorMessage }),
            _ => BadRequest(new { Message = response.ErrorMessage })
        };
    }

    [HttpGet("search")]
    public async Task<ActionResult> SearchDonors([FromQuery] AdminDonorSearchQueryDto query, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var staffId))
            return BadRequest(new { Message = "Invalid staff ID." });

        var response = await _adminDonorService.SearchDonorsAsync(staffId, query, ct);
        return response.ErrorType switch
        {
            ErrorType.None => Ok(response.Value),
            ErrorType.NotFound => NotFound(new { Message = response.ErrorMessage }),
            ErrorType.Unauthorized => Forbid(),
            ErrorType.Conflict => Conflict(new { Message = response.ErrorMessage }),
            _ => BadRequest(new { Message = response.ErrorMessage })
        };
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult> GetDonorDetails(Guid id, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var staffId))
            return BadRequest(new { Message = "Invalid staff ID." });

        var response = await _adminDonorService.GetDonorDetailsAsync(staffId, id, ct);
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
