using Application.Common;
using Application.Features.DonationCenters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[AllowAnonymous]
[Route("api/centers")]
[ApiController]
public class DonationCentersController(IDonationCenterService donationCenterService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DonationCenterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<DonationCenterDto>>> GetAllCenters(
        [FromQuery] string? city,
        CancellationToken ct)
    {
        var response = await donationCenterService.GetAllCentersAsync(city, ct);
        return ToActionResult(response);
    }

    [HttpGet("nearby")]
    [ProducesResponseType(typeof(IReadOnlyList<DonationCenterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<DonationCenterDto>>> GetNearbyCenters(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double radiusKm = 25,
        CancellationToken ct = default)
    {
        var query = new NearbyCentersQueryDto(latitude, longitude, radiusKm);
        var response = await donationCenterService.GetNearbyCentersAsync(query, ct);
        return ToActionResult(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DonationCenterDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DonationCenterDetailsDto>> GetCenterById(
        [FromRoute] Guid id,
        CancellationToken ct)
    {
        var response = await donationCenterService.GetCenterByIdAsync(id, ct);
        return ToActionResult(response);
    }

    private ActionResult<T> ToActionResult<T>(Result<T> response)
    {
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