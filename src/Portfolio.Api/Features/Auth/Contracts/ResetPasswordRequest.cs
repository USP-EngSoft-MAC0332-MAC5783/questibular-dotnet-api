namespace Portfolio.Api.Features.Auth;

public sealed record ResetPasswordRequest(string Token, string NewPassword);