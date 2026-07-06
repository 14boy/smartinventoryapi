using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Views;

public sealed record RegisterView(string FullName, string Email, string Password, UserRole Role = UserRole.Staff);
public sealed record LoginView(string Email, string Password);
public sealed record AuthResultView(string AccessToken, string RefreshToken, UserView User);
public sealed record UserView(Guid Id, string FullName, string Email, UserRole Role, bool EmailVerified);
public sealed record ChangePasswordView(string CurrentPassword, string NewPassword);
public sealed record ForgotPasswordView(string Email);
public sealed record ResetPasswordView(string Email, string Token, string NewPassword);
