using Xunit;
using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Services;
using Moq;
using Microsoft.Extensions.Configuration;

namespace InfluencerAdvertiserPlatform.Tests.Services;

public class AuthenticationServiceTests
{
    private ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private IConfiguration CreateMockConfiguration()
    {
        var configMock = new Mock<IConfiguration>();
        var jwtSettingsMock = new Mock<IConfigurationSection>();

        jwtSettingsMock.Setup(x => x["SecretKey"]).Returns("your-secret-key-change-this-in-production-at-least-32-characters-long");
        jwtSettingsMock.Setup(x => x["Issuer"]).Returns("InfluencerAdvertiserPlatform");
        jwtSettingsMock.Setup(x => x["Audience"]).Returns("InfluencerAdvertiserPlatformUsers");
        jwtSettingsMock.Setup(x => x["ExpirationMinutes"]).Returns("60");

        configMock.Setup(x => x.GetSection("JwtSettings")).Returns(jwtSettingsMock.Object);

        return configMock.Object;
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_CreatesUserSuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, message, token) = await service.RegisterAsync("test@example.com", "password123", "Company");

        // Assert
        Assert.True(success);
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");
        Assert.NotNull(user);
        Assert.Equal("test@example.com", user.Email);
        Assert.Equal(UserRole.Company, user.Role);
        Assert.Equal(UserStatus.Active, user.Status);
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Register first user
        await service.RegisterAsync("test@example.com", "password123", "Company");

        // Act - Try to register with same email
        var (success, message, token) = await service.RegisterAsync("test@example.com", "password456", "Influencer");

        // Assert
        Assert.False(success);
        Assert.Equal("Email already registered", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task RegisterAsync_WithInvalidRole_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, message, token) = await service.RegisterAsync("test@example.com", "password123", "InvalidRole");

        // Assert
        Assert.False(success);
        Assert.Equal("Invalid role", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task RegisterAsync_WithEmptyEmail_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, message, token) = await service.RegisterAsync("", "password123", "Company");

        // Assert
        Assert.False(success);
        Assert.Equal("Email and password are required", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task RegisterAsync_WithEmptyPassword_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, message, token) = await service.RegisterAsync("test@example.com", "", "Company");

        // Assert
        Assert.False(success);
        Assert.Equal("Email and password are required", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task RegisterAsync_CreatesCompanyProfile_WhenRoleIsCompany()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        await service.RegisterAsync("company@example.com", "password123", "Company");

        // Assert
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "company@example.com");
        Assert.NotNull(user);
        var companyProfile = await context.CompanyProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
        Assert.NotNull(companyProfile);
        Assert.Equal(0, companyProfile.Balance);
    }

    [Fact]
    public async Task RegisterAsync_CreatesInfluencerProfile_WhenRoleIsInfluencer()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        await service.RegisterAsync("influencer@example.com", "password123", "Influencer");

        // Assert
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "influencer@example.com");
        Assert.NotNull(user);
        var influencerProfile = await context.InfluencerProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
        Assert.NotNull(influencerProfile);
        Assert.Equal(Platform.Instagram, influencerProfile.Platform);
        Assert.Equal(0, influencerProfile.Score);
        Assert.False(influencerProfile.IsBlacklisted);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Register user first
        await service.RegisterAsync("test@example.com", "password123", "Company");

        // Act
        var (success, message, token) = await service.LoginAsync("test@example.com", "password123");

        // Assert
        Assert.True(success);
        Assert.Equal("Login successful", message);
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Register user first
        await service.RegisterAsync("test@example.com", "password123", "Company");

        // Act
        var (success, message, token) = await service.LoginAsync("test@example.com", "wrongpassword");

        // Assert
        Assert.False(success);
        Assert.Equal("Invalid email or password", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task LoginAsync_WithNonexistentEmail_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, message, token) = await service.LoginAsync("nonexistent@example.com", "password123");

        // Assert
        Assert.False(success);
        Assert.Equal("Invalid email or password", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task LoginAsync_WithBannedUser_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Register user first
        await service.RegisterAsync("test@example.com", "password123", "Company");

        // Ban the user
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");
        user!.Status = UserStatus.Banned;
        await context.SaveChangesAsync();

        // Act
        var (success, message, token) = await service.LoginAsync("test@example.com", "password123");

        // Assert
        Assert.False(success);
        Assert.Equal("Your account has been banned", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task LoginAsync_WithEmptyEmail_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, message, token) = await service.LoginAsync("", "password123");

        // Assert
        Assert.False(success);
        Assert.Equal("Email and password are required", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task LoginAsync_WithEmptyPassword_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, message, token) = await service.LoginAsync("test@example.com", "");

        // Assert
        Assert.False(success);
        Assert.Equal("Email and password are required", message);
        Assert.Null(token);
    }

    [Fact]
    public async Task LogoutAsync_WithValidToken_ReturnsTrue()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Register and login
        await service.RegisterAsync("test@example.com", "password123", "Company");
        var (_, _, token) = await service.LoginAsync("test@example.com", "password123");

        // Act
        var result = await service.LogoutAsync(token!);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task LogoutAsync_WithInvalidToken_ReturnsFalse()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var result = await service.LogoutAsync("invalid-token");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task RefreshTokenAsync_WithValidToken_ReturnsNewToken()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Register and login
        await service.RegisterAsync("test@example.com", "password123", "Company");
        var (_, _, token) = await service.LoginAsync("test@example.com", "password123");

        // Act
        var (success, newToken) = await service.RefreshTokenAsync(token!);

        // Assert
        Assert.True(success);
        Assert.NotNull(newToken);
        Assert.NotEmpty(newToken);
        // Tokens may be the same if generated within the same second, so we just verify a token is returned
    }

    [Fact]
    public async Task RefreshTokenAsync_WithInvalidToken_ReturnsFalse()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Act
        var (success, newToken) = await service.RefreshTokenAsync("invalid-token");

        // Assert
        Assert.False(success);
        Assert.Null(newToken);
    }

    [Fact]
    public async Task RefreshTokenAsync_WithBannedUser_ReturnsFalse()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);

        // Register and login
        await service.RegisterAsync("test@example.com", "password123", "Company");
        var (_, _, token) = await service.LoginAsync("test@example.com", "password123");

        // Ban the user
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");
        user!.Status = UserStatus.Banned;
        await context.SaveChangesAsync();

        // Act
        var (success, newToken) = await service.RefreshTokenAsync(token!);

        // Assert
        Assert.False(success);
        Assert.Null(newToken);
    }

    [Fact]
    public async Task RegisterAsync_PasswordIsHashed_NotStoredInPlaintext()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var service = new AuthenticationService(context, config, auditServiceMock.Object);
        var plainPassword = "password123";

        // Act
        await service.RegisterAsync("test@example.com", plainPassword, "Company");

        // Assert
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");
        Assert.NotNull(user);
        Assert.NotEqual(plainPassword, user.PasswordHash);
        
        // Verify password using SHA256 (same method as service)
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            var hashOfInput = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(plainPassword));
            var hashString = Convert.ToBase64String(hashOfInput);
            Assert.Equal(hashString, user.PasswordHash);
        }
    }
}
