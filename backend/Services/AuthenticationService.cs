using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;

    public AuthenticationService(ApplicationDbContext context, IConfiguration configuration, IAuditService auditService)
    {
        _context = context;
        _configuration = configuration;
        _auditService = auditService;
    }

    public async Task<(bool Success, string Message, string? Token)> RegisterAsync(string email, string password, string role)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (false, "Email and password are required", null);
        }

        // Check if email already exists
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null)
        {
            return (false, "Email already registered", null);
        }

        // Parse role
        if (!Enum.TryParse<UserRole>(role, true, out var userRole))
        {
            return (false, "Invalid role", null);
        }

        // Create new user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = HashPassword(password),
            Role = userRole,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);

        // Create profile based on role
        if (userRole == UserRole.Company)
        {
            var companyProfile = new CompanyProfile
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                CompanyName = "",
                Sector = "",
                City = "",
                Balance = 0,
                CreatedAt = DateTime.UtcNow
            };
            _context.CompanyProfiles.Add(companyProfile);
        }
        else if (userRole == UserRole.Influencer)
        {
            var influencerProfile = new InfluencerProfile
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Platform = Platform.Instagram,
                Username = "",
                FollowerCount = 0,
                AvgViews = 0,
                EngagementRate = 0,
                City = "",
                Niche = "",
                Score = 0,
                IsBlacklisted = false,
                CreatedAt = DateTime.UtcNow
            };
            _context.InfluencerProfiles.Add(influencerProfile);
        }

        await _context.SaveChangesAsync();

        // Log the registration
        await _auditService.LogActionAsync(user.Id, "USER_REGISTERED", "User", user.Id, null, $"{{\"role\":\"{userRole}\"}}");

        // Generate token
        var token = GenerateJwtToken(user);

        return (true, "User registered successfully", token);
    }

    public async Task<(bool Success, string Message, string? Token)> LoginAsync(string email, string password)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (false, "Email and password are required", null);
        }

        // Find user
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
        {
            return (false, "Invalid email or password", null);
        }

        // Check if user is banned
        if (user.Status == UserStatus.Banned)
        {
            return (false, "Your account has been banned", null);
        }

        // Verify password
        if (!VerifyPassword(password, user.PasswordHash))
        {
            return (false, "Invalid email or password", null);
        }

        // Log the login
        await _auditService.LogActionAsync(user.Id, "USER_LOGIN", "User", user.Id);

        // Generate token
        var token = GenerateJwtToken(user);

        return (true, "Login successful", token);
    }

    public async Task<bool> LogoutAsync(string token)
    {
        // In a real implementation, you would invalidate the token
        // For now, we just log the logout action
        try
        {
            var principal = GetPrincipalFromToken(token);
            if (principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value is string userIdStr && Guid.TryParse(userIdStr, out var userId))
            {
                await _auditService.LogActionAsync(userId, "USER_LOGOUT", "User", userId);
                return true;
            }
        }
        catch
        {
            // Token is invalid or expired
        }

        return false;
    }

    public async Task<(bool Success, string? Token)> RefreshTokenAsync(string token)
    {
        try
        {
            var principal = GetPrincipalFromToken(token);
            if (principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value is string userIdStr && Guid.TryParse(userIdStr, out var userId))
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null && user.Status != UserStatus.Banned)
                {
                    var newToken = GenerateJwtToken(user);
                    return (true, newToken);
                }
            }
        }
        catch
        {
            // Token is invalid or expired
        }

        return (false, null);
    }

    private string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    private bool VerifyPassword(string password, string hash)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashOfInput = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            var hashString = Convert.ToBase64String(hashOfInput);
            return hashString == hash;
        }
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "your-secret-key-change-this-in-production-at-least-32-characters-long";
        var issuer = jwtSettings["Issuer"] ?? "InfluencerAdvertiserPlatform";
        var audience = jwtSettings["Audience"] ?? "InfluencerAdvertiserPlatformUsers";
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private ClaimsPrincipal? GetPrincipalFromToken(string token)
    {
        try
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? "your-secret-key-change-this-in-production-at-least-32-characters-long";
            var issuer = jwtSettings["Issuer"] ?? "InfluencerAdvertiserPlatform";
            var audience = jwtSettings["Audience"] ?? "InfluencerAdvertiserPlatformUsers";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = false // Don't validate lifetime for refresh
            }, out SecurityToken securityToken);

            return principal;
        }
        catch
        {
            return null;
        }
    }
}
