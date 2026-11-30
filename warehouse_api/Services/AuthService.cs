using AutoMapper;
using Microsoft.AspNetCore.Identity;
using warehouse_api.Domain;
using warehouse_api.DTOs.Auth;
using warehouse_api.Repositories.Interfaces;
using warehouse_api.Services.Interfaces;

namespace warehouse_api.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher<Employee> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly ITokenService _tokenService;

    public AuthService(
        IAuthRepository authRepository,
        IEmployeeRepository employeeRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher<Employee> passwordHasher,
        IMapper mapper,
        ITokenService tokenService)
    {
        _authRepository = authRepository;
        _employeeRepository = employeeRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _tokenService = tokenService;
    }

    public async Task<AuthTokenResult> LoginAsync(
        LoginRequestDto request)
    {
        var employee = await _authRepository.GetByUserNameAsync(
            request.UserName.Trim());

        if (employee is null)
        {
            throw new UnauthorizedAccessException(
                "Invalid username or password.");
        }

        var passwordResult = _passwordHasher.VerifyHashedPassword(
            employee,
            employee.PasswordHash,
            request.Password);

        if (passwordResult == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException(
                "Invalid username or password.");
        }

        if (!employee.IsActive)
        {
            throw new UnauthorizedAccessException(
                "The account is inactive.");
        }

        return await CreateTokenPairAsync(employee, Guid.NewGuid());
    }

    public async Task<AuthTokenResult> RefreshAsync(
        string rawRefreshToken)
    {
        var tokenHash =
            _tokenService.HashRefreshToken(rawRefreshToken);

        var currentToken =
            await _refreshTokenRepository.GetByHashAsync(tokenHash);

        if (currentToken is null ||
            currentToken.RevokedAtUtc is not null ||
            currentToken.ExpiresAtUtc <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException(
                "Refresh token is invalid or expired.");
        }

        var employee = await _employeeRepository.GetByIdAsync(
            currentToken.EmpId);

        if (employee is null || !employee.IsActive)
        {
            throw new UnauthorizedAccessException(
                "The account is unavailable.");
        }

        var now = DateTime.UtcNow;

        var (newRefreshToken, refreshTokenExpiresAtUtc) =
            _tokenService.CreateRefreshToken();

        var newRefreshTokenHash =
            _tokenService.HashRefreshToken(newRefreshToken);


        currentToken.RevokedAtUtc = now;
        currentToken.ReplacedByTokenHash = newRefreshTokenHash;

        var nextRefreshToken = new RefreshToken
        {
            EmpId = employee.EmpId,
            TokenHash = newRefreshTokenHash,
            FamilyId = currentToken.FamilyId,
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshTokenExpiresAtUtc
        };

        await _refreshTokenRepository.AddAsync(nextRefreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return CreateResponse(
            employee,
            newRefreshToken,
            refreshTokenExpiresAtUtc);
    }

    public async Task RevokeAsync(string? rawRefreshToken)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            return;
        }

        var tokenHash =
            _tokenService.HashRefreshToken(rawRefreshToken);

        var refreshToken =
            await _refreshTokenRepository.GetByHashAsync(tokenHash);

        if (refreshToken is null ||
            refreshToken.RevokedAtUtc is not null)
        {
            return;
        }

        refreshToken.RevokedAtUtc = DateTime.UtcNow;

        await _refreshTokenRepository.SaveChangesAsync();
    }

    private async Task<AuthTokenResult> CreateTokenPairAsync(
        Employee employee,
        Guid familyId)
    {
        var (accessToken, accessTokenExpiresAtUtc) =
            _tokenService.CreateAccessToken(employee);

        var (refreshToken, refreshTokenExpiresAtUtc) =
            _tokenService.CreateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            EmpId = employee.EmpId,
            TokenHash = _tokenService.HashRefreshToken(refreshToken),
            FamilyId = familyId,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = refreshTokenExpiresAtUtc
        };

        await _refreshTokenRepository.AddAsync(refreshTokenEntity);
        await _refreshTokenRepository.SaveChangesAsync();

        var response = _mapper.Map<LoginResponseDto>(employee);
        response.AccessToken = accessToken;
        response.AccessTokenExpiresAtUtc = accessTokenExpiresAtUtc;

        return new AuthTokenResult(
            response,
            refreshToken,
            refreshTokenExpiresAtUtc);
    }

    private AuthTokenResult CreateResponse(
        Employee employee,
        string refreshToken,
        DateTime refreshTokenExpiresAtUtc)
    {
        var (accessToken, accessTokenExpiresAtUtc) =
            _tokenService.CreateAccessToken(employee);

        var response = _mapper.Map<LoginResponseDto>(employee);
        response.AccessToken = accessToken;
        response.AccessTokenExpiresAtUtc = accessTokenExpiresAtUtc;

        return new AuthTokenResult(
            response,
            refreshToken,
            refreshTokenExpiresAtUtc);
    }
}