using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartInventory.Api.Views;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

[Authorize(Roles = "Admin")]
public sealed class UsersController(IRepository<User> repository, IPasswordHasher passwordHasher) : CrudController<User, RegisterView>(repository)
{
    protected override User MapToEntity(RegisterView view)
    {
        return new User
        {
            FullName = view.FullName,
            Email = view.Email.ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(view.Password),
            Role = view.Role
        };
    }

    [AllowAnonymous]
    [HttpGet("profile/{id:guid}")]
    public async Task<ActionResult<UserView>> Profile(Guid id, CancellationToken cancellationToken)
    {
        var user = await Repository.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(new UserView(user.Id, user.FullName, user.Email, user.Role, user.EmailVerified));
    }

    [AllowAnonymous]
    [HttpPost("{id:guid}/change-password")]
    public async Task<IActionResult> ChangePassword(Guid id, ChangePasswordView view, CancellationToken cancellationToken)
    {
        var user = await Repository.GetByIdAsync(id, cancellationToken);
        if (user is null || !passwordHasher.Verify(view.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(new ApiMessage("Current password is invalid."));
        }

        user.PasswordHash = passwordHasher.Hash(view.NewPassword);
        await Repository.UpdateAsync(id, user, cancellationToken);
        return Ok(new ApiMessage("Password changed."));
    }
}
