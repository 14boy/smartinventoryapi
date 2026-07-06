using Microsoft.AspNetCore.Mvc;
using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IRepository<User> users, IPasswordHasher passwordHasher, ITokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResultView>> Register(RegisterView view, CancellationToken cancellationToken)
    {
        var existing = (await users.GetAllAsync(cancellationToken)).FirstOrDefault(user => user.Email.Equals(view.Email, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            return Conflict(new ApiMessage("Email already exists."));
        }

        var user = await users.AddAsync(new User
        {
            FullName = view.FullName,
            Email = view.Email.ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(view.Password),
            Role = view.Role,
            EmailVerificationToken = Guid.NewGuid().ToString("N")
        }, cancellationToken);

        var refreshToken = tokenService.CreateRefreshToken(user.Id);
        user.RefreshTokens.Add(refreshToken);
        await users.UpdateAsync(user.Id, user, cancellationToken);
        return Ok(ToAuthResult(user, refreshToken.Token));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResultView>> Login(LoginView view, CancellationToken cancellationToken)
    {
        var user = (await users.GetAllAsync(cancellationToken)).FirstOrDefault(item => item.Email.Equals(view.Email, StringComparison.OrdinalIgnoreCase));
        if (user is null || !passwordHasher.Verify(view.Password, user.PasswordHash))
        {
            return Unauthorized(new ApiMessage("Invalid email or password."));
        }

        var refreshToken = tokenService.CreateRefreshToken(user.Id);
        user.RefreshTokens.Add(refreshToken);
        await users.UpdateAsync(user.Id, user, cancellationToken);
        return Ok(ToAuthResult(user, refreshToken.Token));
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(string email, string token, CancellationToken cancellationToken)
    {
        var user = (await users.GetAllAsync(cancellationToken)).FirstOrDefault(item => item.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        if (user is null || user.EmailVerificationToken != token)
        {
            return BadRequest(new ApiMessage("Invalid email verification token."));
        }

        user.EmailVerified = true;
        user.EmailVerificationToken = null;
        await users.UpdateAsync(user.Id, user, cancellationToken);
        return Ok(new ApiMessage("Email verified."));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordView view, CancellationToken cancellationToken)
    {
        var user = (await users.GetAllAsync(cancellationToken)).FirstOrDefault(item => item.Email.Equals(view.Email, StringComparison.OrdinalIgnoreCase));
        if (user is not null)
        {
            user.PasswordResetToken = Guid.NewGuid().ToString("N");
            user.PasswordResetExpiresAt = DateTimeOffset.UtcNow.AddMinutes(30);
            await users.UpdateAsync(user.Id, user, cancellationToken);
        }

        return Ok(new ApiMessage("If the email exists, a password reset token has been generated."));
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordView view, CancellationToken cancellationToken)
    {
        var user = (await users.GetAllAsync(cancellationToken)).FirstOrDefault(item => item.Email.Equals(view.Email, StringComparison.OrdinalIgnoreCase));
        if (user is null || user.PasswordResetToken != view.Token || user.PasswordResetExpiresAt < DateTimeOffset.UtcNow)
        {
            return BadRequest(new ApiMessage("Invalid or expired reset token."));
        }

        user.PasswordHash = passwordHasher.Hash(view.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetExpiresAt = null;
        await users.UpdateAsync(user.Id, user, cancellationToken);
        return Ok(new ApiMessage("Password reset successful."));
    }

    private AuthResultView ToAuthResult(User user, string refreshToken)
    {
        return new AuthResultView(tokenService.CreateAccessToken(user), refreshToken, new UserView(user.Id, user.FullName, user.Email, user.Role, user.EmailVerified));
    }
}
