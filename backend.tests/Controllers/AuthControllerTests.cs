using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Controllers;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Services;
using Moq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InfluencerAdvertiserPlatform.Tests.Controllers;

public class AuthControllerTests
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

    private AuthController CreateAuthController(ApplicationDbContext context)
    {
        var config = CreateMockConfiguration();
        var auditServiceMock = new Mock<IAuditService>();
        var authService = new AuthenticationService(context, config, auditServiceMock.Object);
        var loggerMock = new Mock<ILogger<AuthController>>();
        var emailServiceMock = new Mock<IEmailService>();
        
        // Use real validation service with logger mock
        var validationLoggerMock = new Mock<ILogger<ValidationService>>();
        var validationService = new ValidationService(validationLoggerMock.Object);
        
        return new AuthController(authService, emailServiceMock.Object, validationService, loggerMock.Object);
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsOkResult()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password@123",
            Role = "Company"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.NotNull(okResult.Value);
        // Verify the response contains a token by checking the object has the expected properties
        var responseType = okResult.Value.GetType();
        Assert.NotNull(responseType.GetProperty("token"));
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password@123",
            Role = "Company"
        };

        // Register first user
        await controller.Register(request);

        // Act - Try to register with same email
        var result = await controller.Register(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "invalid-email",
            Password = "Password@123",
            Role = "Company"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Register_WithShortPassword_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Pass@1",
            Role = "Company"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidRole_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password@123",
            Role = "InvalidRole"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Register_WithNullRequest_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);

        // Act
        var result = await controller.Register(null);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Register_WithEmptyEmail_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "",
            Password = "Password@123",
            Role = "Company"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Register_WithEmptyPassword_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "",
            Role = "Company"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkResult()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        
        // Register first
        var registerRequest = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password@123",
            Role = "Company"
        };
        await controller.Register(registerRequest);

        // Act
        var loginRequest = new LoginRequest
        {
            Email = "test@example.com",
            Password = "Password@123"
        };
        var result = await controller.Login(loginRequest);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.NotNull(okResult.Value);
        var responseType = okResult.Value.GetType();
        Assert.NotNull(responseType.GetProperty("token"));
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        
        // Register first
        var registerRequest = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password@123",
            Role = "Company"
        };
        await controller.Register(registerRequest);

        // Act
        var loginRequest = new LoginRequest
        {
            Email = "test@example.com",
            Password = "WrongPassword@123"
        };
        var result = await controller.Login(loginRequest);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);
    }

    [Fact]
    public async Task Login_WithNonexistentEmail_ReturnsUnauthorized()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);

        // Act
        var loginRequest = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "Password@123"
        };
        var result = await controller.Login(loginRequest);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);
    }

    [Fact]
    public async Task Login_WithEmptyEmail_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);

        // Act
        var loginRequest = new LoginRequest
        {
            Email = "",
            Password = "Password@123"
        };
        var result = await controller.Login(loginRequest);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Login_WithEmptyPassword_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);

        // Act
        var loginRequest = new LoginRequest
        {
            Email = "test@example.com",
            Password = ""
        };
        var result = await controller.Login(loginRequest);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Login_WithNullRequest_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);

        // Act
        var result = await controller.Login(null);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Logout_WithValidToken_ReturnsOkResult()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        
        // Register and login
        var registerRequest = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password@123",
            Role = "Company"
        };
        var registerResult = await controller.Register(registerRequest);
        var okResult = registerResult as OkObjectResult;
        Assert.NotNull(okResult);
        
        // Extract token from response using reflection
        var responseType = okResult.Value.GetType();
        var tokenProperty = responseType.GetProperty("token");
        Assert.NotNull(tokenProperty);
        var token = tokenProperty.GetValue(okResult.Value) as string;
        Assert.NotNull(token);

        // Act
        controller.ControllerContext.HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext.Request.Headers["Authorization"] = $"Bearer {token}";
        var result = await controller.Logout();

        // Assert
        var logoutOkResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, logoutOkResult.StatusCode);
    }

    [Fact]
    public async Task Logout_WithoutToken_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        controller.ControllerContext.HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();

        // Act
        var result = await controller.Logout();

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task RefreshToken_WithValidToken_ReturnsOkResult()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        
        // Register and login
        var registerRequest = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password@123",
            Role = "Company"
        };
        var registerResult = await controller.Register(registerRequest);
        var okResult = registerResult as OkObjectResult;
        Assert.NotNull(okResult);
        
        // Extract token from response using reflection
        var responseType = okResult.Value.GetType();
        var tokenProperty = responseType.GetProperty("token");
        Assert.NotNull(tokenProperty);
        var token = tokenProperty.GetValue(okResult.Value) as string;
        Assert.NotNull(token);

        // Act
        var refreshRequest = new RefreshTokenRequest { Token = token };
        var result = await controller.RefreshToken(refreshRequest);

        // Assert
        var refreshOkResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, refreshOkResult.StatusCode);
        Assert.NotNull(refreshOkResult.Value);
        var refreshResponseType = refreshOkResult.Value.GetType();
        Assert.NotNull(refreshResponseType.GetProperty("token"));
    }

    [Fact]
    public async Task RefreshToken_WithInvalidToken_ReturnsUnauthorized()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);

        // Act
        var refreshRequest = new RefreshTokenRequest { Token = "invalid-token" };
        var result = await controller.RefreshToken(refreshRequest);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);
    }

    [Fact]
    public async Task RefreshToken_WithNullToken_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);

        // Act
        var refreshRequest = new RefreshTokenRequest { Token = null };
        var result = await controller.RefreshToken(refreshRequest);

        // Assert
        var badResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Register_WithInfluencerRole_CreatesInfluencerProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "influencer@example.com",
            Password = "Password@123",
            Role = "Influencer"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "influencer@example.com");
        Assert.NotNull(user);
        var influencerProfile = await context.InfluencerProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
        Assert.NotNull(influencerProfile);
    }

    [Fact]
    public async Task Register_WithCompanyRole_CreatesCompanyProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var controller = CreateAuthController(context);
        var request = new RegisterRequest
        {
            Email = "company@example.com",
            Password = "Password@123",
            Role = "Company"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "company@example.com");
        Assert.NotNull(user);
        var companyProfile = await context.CompanyProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
        Assert.NotNull(companyProfile);
    }
}
