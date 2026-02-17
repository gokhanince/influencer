using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuthController> _logger;
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;

    public AuthController(ApplicationDbContext context, ILogger<AuthController> logger, IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _secretKey = configuration["JwtSettings:SecretKey"] ?? "your-secret-key-change-this-in-production-at-least-32-characters-long";
        _issuer = configuration["JwtSettings:Issuer"] ?? "InfluencerAdvertiserPlatform";
        _audience = configuration["JwtSettings:Audience"] ?? "InfluencerAdvertiserPlatformUsers";
    }

    /// <summary>
    /// User login
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { success = false, message = "Email and password are required" });
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

            if (user == null)
            {
                return Unauthorized(new { success = false, message = "Invalid email or password" });
            }

            if (user.Status == UserStatus.Banned)
            {
                return Unauthorized(new { success = false, message = "Account is banned" });
            }

            // Verify password (simple hash verification for demo)
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { success = false, message = "Invalid email or password" });
            }

            var token = GenerateJwtToken(user);

            return Ok(new { 
                success = true, 
                message = "Login successful",
                token,
                user = new {
                    id = user.Id,
                    email = user.Email,
                    role = user.Role.ToString(),
                    status = user.Status.ToString()
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// User registration
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.Role))
            {
                return BadRequest(new { success = false, message = "Email, password, and role are required" });
            }

            // Check if user already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

            if (existingUser != null)
            {
                return BadRequest(new { success = false, message = "User with this email already exists" });
            }

            // Parse role
            if (!Enum.TryParse<UserRole>(request.Role, true, out var userRole))
            {
                return BadRequest(new { success = false, message = "Invalid role" });
            }

            // Create new user
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = userRole,
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);

            // Create profile based on role
            if (userRole == UserRole.Influencer)
            {
                var influencerProfile = new InfluencerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = newUser.Id,
                    Platform = Platform.Instagram,
                    Username = request.Username ?? "",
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
            else if (userRole == UserRole.Company)
            {
                var companyProfile = new CompanyProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = newUser.Id,
                    CompanyName = request.CompanyName ?? "",
                    Sector = "",
                    City = "",
                    Balance = 0,
                    CreatedAt = DateTime.UtcNow
                };
                _context.CompanyProfiles.Add(companyProfile);
            }

            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(newUser);

            return Ok(new { 
                success = true, 
                message = "Registration successful",
                token,
                user = new {
                    id = newUser.Id,
                    email = newUser.Email,
                    role = newUser.Role.ToString(),
                    status = newUser.Status.ToString()
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Create test user (for development only)
    /// </summary>
    [HttpPost("create-test-user")]
    public async Task<IActionResult> CreateTestUser()
    {
        try
        {
            // Check if test user already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");
            if (existingUser != null)
            {
                return Ok(new { success = true, message = "Test user already exists" });
            }

            // Create test user
            var testUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "test@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = UserRole.Influencer,
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(testUser);

            // Create influencer profile
            var influencerProfile = new InfluencerProfile
            {
                Id = Guid.NewGuid(),
                UserId = testUser.Id,
                Platform = Platform.Instagram,
                Username = "testuser",
                FollowerCount = 1000,
                AvgViews = 500,
                EngagementRate = 3.5m,
                City = "Istanbul",
                Niche = "Fashion",
                Score = 75,
                IsBlacklisted = false,
                CreatedAt = DateTime.UtcNow
            };
            _context.InfluencerProfiles.Add(influencerProfile);

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Test user created successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating test user");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// Create test admin user (for development only)
    /// </summary>
    [HttpPost("create-test-admin")]
    public async Task<IActionResult> CreateTestAdmin()
    {
        try
        {
            // Check if admin user already exists
            var existingAdmin = await _context.Users.FirstOrDefaultAsync(u => u.Email == "admin@example.com");
            if (existingAdmin != null)
            {
                return Ok(new { success = true, message = "Admin user already exists" });
            }

            // Create admin user
            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = UserRole.Admin,
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(adminUser);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Admin user created successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating test admin");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("status", user.Status.ToString())
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = _issuer,
            Audience = _audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? CompanyName { get; set; }
}
