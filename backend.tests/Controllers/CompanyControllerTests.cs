using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using InfluencerAdvertiserPlatform.Controllers;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Services;
using Moq;

namespace InfluencerAdvertiserPlatform.Tests.Controllers;

public class CompanyControllerTests
{
    private ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private async Task<(User, CompanyProfile)> CreateTestCompanyAsync(ApplicationDbContext context)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "company@example.com",
            PasswordHash = "hashedpassword",
            Role = UserRole.Company,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var profile = new CompanyProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            CompanyName = "Test Company",
            Sector = "Technology",
            City = "New York",
            Balance = 0,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        context.CompanyProfiles.Add(profile);
        await context.SaveChangesAsync();

        return (user, profile);
    }

    private CompanyController CreateControllerWithUser(ICompanyProfileService service, Guid userId)
    {
        var campaignServiceMock = new Mock<ICampaignService>();
        var loggerMock = new Mock<ILogger<CompanyController>>();
        var controller = new CompanyController(service, campaignServiceMock.Object, loggerMock.Object);

        // Mock the User principal with claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, "company@example.com"),
            new Claim(ClaimTypes.Role, "Company")
        };

        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var principal = new ClaimsPrincipal(identity);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        return controller;
    }

    private T GetPropertyValue<T>(object obj, string propertyName)
    {
        var prop = obj.GetType().GetProperty(propertyName);
        if (prop != null)
        {
            return (T)prop.GetValue(obj);
        }
        throw new InvalidOperationException($"Property {propertyName} not found");
    }

    [Fact]
    public async Task GetProfile_WithValidUser_ReturnsOkWithProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        // Act
        var result = await controller.GetProfile();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        Assert.Equal("Test Company", GetPropertyValue<string>(okResult.Value, "companyName"));
        Assert.Equal("Technology", GetPropertyValue<string>(okResult.Value, "sector"));
        Assert.Equal("New York", GetPropertyValue<string>(okResult.Value, "city"));
        Assert.Equal(0, GetPropertyValue<decimal>(okResult.Value, "balance"));
    }

    [Fact]
    public async Task GetProfile_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var campaignServiceMock = new Mock<ICampaignService>();
        var loggerMock = new Mock<ILogger<CompanyController>>();
        var controller = new CompanyController(service, campaignServiceMock.Object, loggerMock.Object);

        // Act
        var result = await controller.GetProfile();

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.NotNull(unauthorizedResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithValidData_ReturnsOkWithUpdatedProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        var request = new UpdateCompanyProfileRequest
        {
            CompanyName = "Updated Company",
            Sector = "Finance",
            City = "Los Angeles"
        };

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        Assert.Equal("Profile updated successfully", GetPropertyValue<string>(okResult.Value, "message"));
        var profile = GetPropertyValue<object>(okResult.Value, "profile");
        Assert.Equal("Updated Company", GetPropertyValue<string>(profile, "companyName"));
        Assert.Equal("Finance", GetPropertyValue<string>(profile, "sector"));
        Assert.Equal("Los Angeles", GetPropertyValue<string>(profile, "city"));
    }

    [Fact]
    public async Task UpdateProfile_WithMissingFields_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        var request = new UpdateCompanyProfileRequest
        {
            CompanyName = "Updated Company",
            Sector = null,
            City = "Los Angeles"
        };

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task Deposit_WithPositiveAmount_ReturnsOkWithUpdatedBalance()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        var request = new DepositRequest { Amount = 1000 };

        // Act
        var result = await controller.Deposit(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        Assert.Equal("Deposit successful", GetPropertyValue<string>(okResult.Value, "message"));
        Assert.Equal(1000, GetPropertyValue<decimal>(okResult.Value, "balance"));
        Assert.Equal(1000, GetPropertyValue<decimal>(okResult.Value, "depositAmount"));
    }

    [Fact]
    public async Task Deposit_WithZeroAmount_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        var request = new DepositRequest { Amount = 0 };

        // Act
        var result = await controller.Deposit(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task Deposit_WithNegativeAmount_ReturnsBadRequest()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        var request = new DepositRequest { Amount = -100 };

        // Act
        var result = await controller.Deposit(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task GetBalance_WithValidUser_ReturnsOkWithBalance()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        // Deposit some funds first
        await service.DepositAsync(user.Id, 5000);

        // Act
        var result = await controller.GetBalance();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        Assert.Equal(5000, GetPropertyValue<decimal>(okResult.Value, "balance"));
    }

    [Fact]
    public async Task GetBalance_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var campaignServiceMock = new Mock<ICampaignService>();
        var loggerMock = new Mock<ILogger<CompanyController>>();
        var controller = new CompanyController(service, campaignServiceMock.Object, loggerMock.Object);

        // Act
        var result = await controller.GetBalance();

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.NotNull(unauthorizedResult.Value);
    }

    [Fact]
    public async Task Deposit_WithMultipleDeposits_AccumulatesBalance()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);
        var controller = CreateControllerWithUser(service, user.Id);

        // Act
        await controller.Deposit(new DepositRequest { Amount = 1000 });
        await controller.Deposit(new DepositRequest { Amount = 500 });
        var result = await controller.GetBalance();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1500, GetPropertyValue<decimal>(okResult.Value, "balance"));
    }
}
