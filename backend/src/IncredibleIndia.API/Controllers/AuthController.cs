using System.Security.Claims;
using IncredibleIndia.API.Common;
using IncredibleIndia.API.Contracts.Auth;
using IncredibleIndia.Domain.Entities;
using IncredibleIndia.Domain.Enums;
using IncredibleIndia.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncredibleIndia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ApplicationDbContext context, JwtTokenGenerator tokenGenerator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        bool emailExists = await context.Users.AnyAsync(x => x.Email == normalizedEmail);
        if (emailExists)
        {
            return BadRequest("Email is already registered.");
        }

        User? referrer = null;
        if (!string.IsNullOrWhiteSpace(request.ReferralCode))
        {
            referrer = await context.Users.FirstOrDefaultAsync(x => x.ReferralCode == request.ReferralCode.Trim().ToUpperInvariant());
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = normalizedEmail,
            PasswordHash = PasswordHasher.Hash(request.Password),
            Country = request.Country.Trim(),
            Role = UserRole.Traveler,
            ReferralCode = $"II{Random.Shared.Next(100000, 999999)}",
            ReferredByUserId = referrer?.Id
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        (string token, DateTime expiresAtUtc) = tokenGenerator.Generate(user);

        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            FullName = $"{user.FirstName} {user.LastName}",
            Email = user.Email,
            ReferralCode = user.ReferralCode
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        User? user = await context.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail);

        if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid email or password.");
        }

        (string token, DateTime expiresAtUtc) = tokenGenerator.Generate(user);

        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            FullName = $"{user.FirstName} {user.LastName}",
            Email = user.Email,
            ReferralCode = user.ReferralCode
        });
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<object> Me()
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        return Ok(new
        {
            UserId = userId,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email"),
            Role = User.FindFirstValue(ClaimTypes.Role),
            ReferralCode = User.FindFirstValue("referral_code")
        });
    }
}
