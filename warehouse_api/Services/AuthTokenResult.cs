using warehouse_api.DTOs.Auth;

namespace warehouse_api.Services;

public sealed record AuthTokenResult(
    LoginResponseDto Response,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc);