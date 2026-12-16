using System.Security.Claims;
using Application.Features.Wallet;
using Microsoft.AspNetCore.Mvc;
using Application.Common;
namespace Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;

    public WalletController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpGet("credit")]
    [ProducesResponseType(typeof(UserCreditResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserCreditResponseDto>> GetCredit(CancellationToken ct)
    {
        var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(UserId) || !Guid.TryParse(UserId, out var userId))
            return Unauthorized(new { message = "Invalid or missing user identity." });

        var response = await _walletService.GetUserCreditAsync(userId, ct);

        return response.ErrorType switch
        {
            ErrorType.None => Ok(response.Value),
            ErrorType.NotFound => NotFound(new { Message = response.ErrorMessage }),
            ErrorType.Unauthorized => Forbid(),
            ErrorType.Conflict => Conflict(new { Message = response.ErrorMessage }),
            _ => BadRequest(new { Message = response.ErrorMessage })
        };
    }

    [HttpPost("transfer")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Transfer(
        [FromBody] TransferBloodUnitsDto transferBloodUnitsDto,
        CancellationToken ct)
    {
        var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(UserId) || !Guid.TryParse(UserId, out var userId))
            return Unauthorized(new { message = "Invalid or missing user identity." });
            
        var response = await _walletService.TransferCreditsAsync(userId, transferBloodUnitsDto, ct);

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