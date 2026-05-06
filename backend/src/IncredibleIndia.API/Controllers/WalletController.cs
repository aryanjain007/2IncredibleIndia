using System.Security.Claims;
using IncredibleIndia.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncredibleIndia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WalletController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<object>> GetMyWallet()
    {
        string? sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(sub, out Guid userId))
        {
            return Unauthorized();
        }

        var wallet = await context.Wallets
            .Include(x => x.Transactions.OrderByDescending(t => t.CreatedAtUtc))
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (wallet is null)
        {
            return Ok(new
            {
                Balance = 0m,
                Transactions = Array.Empty<object>()
            });
        }

        return Ok(new
        {
            wallet.Balance,
            Transactions = wallet.Transactions.Select(x => new
            {
                x.Id,
                x.Amount,
                x.Type,
                x.Description,
                x.CreatedAtUtc
            })
        });
    }
}
