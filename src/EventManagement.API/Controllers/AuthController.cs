using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using EventManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
namespace EventManagement.API.Controllers;
/// <summary>Manages account creation, authentication, recovery, and the caller profile.</summary>
[ApiController, Asp.Versioning.ApiVersion(1.0), Route("api/v{version:apiVersion}/auth")]
public sealed class AuthController(UserManager<ApplicationUser> users, IConfiguration config, IEmailService email) : ControllerBase
{
    /// <summary>Creates a Participant account.</summary>
    [AllowAnonymous, HttpPost("register"), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var user = new ApplicationUser { UserName = request.Email, Email = request.Email, DisplayName = request.DisplayName, IsActive = true };
        var result = await users.CreateAsync(user, request.Password); if (!result.Succeeded) return BadRequest(new ValidationProblemDetails(result.Errors.GroupBy(x => x.Code).ToDictionary(g => g.Key, g => g.Select(x => x.Description).ToArray())));
        var roleResult = await users.AddToRoleAsync(user, "Participant"); if (!roleResult.Succeeded) { await users.DeleteAsync(user); return Problem("Unable to assign Participant role.", statusCode: 500); }
        return CreatedAtAction(nameof(Me), new { version = "1" }, new { user.Id, user.Email, user.DisplayName });
    }
    [AllowAnonymous, HttpPost("login"), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || !user.IsActive || !await users.CheckPasswordAsync(user, request.Password)) return Unauthorized(new ProblemDetails { Status = 401, Title = "Invalid credentials." });
        var roles = await users.GetRolesAsync(user); var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, user.Id), new(JwtRegisteredClaimNames.Email, user.Email!), new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Name, user.DisplayName ?? user.Email!) };
        claims.AddRange(roles.Select(x => new Claim("role", x))); var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)); var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddMinutes(config.GetValue("Jwt:ExpiryMinutes", 60)), signingCredentials: creds);
        return Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token), expiresAt = token.ValidTo, user = new { user.Id, user.Email, user.DisplayName, roles } });
    }
    [Authorize(Policy = "AnyAuthenticated"), HttpPost("logout")]
    public IActionResult Logout() => NoContent();
    [Authorize(Policy = "AnyAuthenticated"), HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct) { var user = await users.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!); return user is null ? NotFound() : Ok(new { user.Id, user.Email, user.DisplayName, user.PhoneNumber, roles = await users.GetRolesAsync(user) }); }
    [Authorize(Policy = "AnyAuthenticated"), HttpPut("me")]
    public async Task<IActionResult> UpdateProfile(ProfileRequest request, CancellationToken ct) { var user = await users.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!); if (user is null) return NotFound(); user.DisplayName = request.DisplayName; user.PhoneNumber = request.PhoneNumber; var result = await users.UpdateAsync(user); return result.Succeeded ? NoContent() : BadRequest(new ValidationProblemDetails(result.Errors.GroupBy(x => x.Code).ToDictionary(g => g.Key, g => g.Select(x => x.Description).ToArray()))); }
    [AllowAnonymous, HttpPost("forgot-password"), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct) { var user = await users.FindByEmailAsync(request.Email); if (user is not null) { var token = await users.GeneratePasswordResetTokenAsync(user); await email.SendAsync(request.Email, "Password reset", $"Use this reset token: {token}", ct); } return Accepted(new { message = "If the account exists, password reset instructions will be sent." }); }
    [AllowAnonymous, HttpPost("reset-password"), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword([FromQuery] string emailAddress, ResetPasswordRequest request, CancellationToken ct) { var user = await users.FindByEmailAsync(emailAddress); if (user is null) return BadRequest(new ProblemDetails { Status = 400, Title = "Invalid reset request." }); var result = await users.ResetPasswordAsync(user, request.Token, request.NewPassword); return result.Succeeded ? NoContent() : BadRequest(new ValidationProblemDetails(result.Errors.GroupBy(x => x.Code).ToDictionary(g => g.Key, g => g.Select(x => x.Description).ToArray()))); }
}
