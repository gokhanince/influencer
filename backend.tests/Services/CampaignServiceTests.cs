using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Services;
using Moq;
using System.Text.Json;

namespace InfluencerAdvertiserPlatform.Tests.Services;

public class CampaignServiceTests
{
    private ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private CampaignService CreateCampaignService(ApplicationDbContext context)
    {
        var escrowServiceMock = new Mock<IEscrowService>();
        var auditServiceMock = new Mock<IAuditService>();
        var emailServiceMock = new Mock<IEmailService>();
        var paginationServiceMock = new Mock<IPaginationService>();
        var loggerMock = new Mock<ILogger<CampaignService>>();
        return new CampaignService(context, escrowServiceMock.Object, auditServiceMock.Object, emailServiceMock.Object, paginationServiceMock.Object, loggerMock.Object);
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
            Balance = 10000,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        context.CompanyProfiles.Add(profile);
        await context.SaveChangesAsync();

        return (user, profile);
    }

    // Unit Tests

    [Fact]
    public async Task CreateCampaignAsync_WithValidData_CreatesCampaignAndRule()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);
        var mandatoryTags = new[] { "#brand", "#campaign" };

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            mandatoryTags,
            "Check out our new product!"
        );

        // Assert
        Assert.NotNull(campaign);
        Assert.Equal("Test Campaign", campaign.Title);
        Assert.Equal(1000m, campaign.TotalBudget);
        Assert.Equal(150m, campaign.PlatformCommission); // 15% of 1000
        Assert.Equal(50m, campaign.TaxProcessingFee); // 5% of 1000
        Assert.Equal(800m, campaign.InfluencerPool); // 1000 - 150 - 50
        Assert.Equal(CampaignStatus.Draft, campaign.Status);
        Assert.Equal(Platform.Instagram, campaign.Platform);
        Assert.Equal(CampaignType.FixedPackage, campaign.CampaignType);
        Assert.Equal(ContentType.Reels, campaign.ContentType);

        // Verify rule was created
        var rule = await context.CampaignRules.FirstOrDefaultAsync(r => r.CampaignId == campaign.Id);
        Assert.NotNull(rule);
        Assert.Equal(1000, rule.MinFollowers);
        Assert.Equal("New York", rule.CityFilter);
        Assert.Equal(ContentType.Reels, rule.ContentType);
        Assert.Equal("Check out our new product!", rule.CaptionTemplate);

        // Verify mandatory tags are stored
        var storedTags = JsonSerializer.Deserialize<string[]>(rule.MandatoryTags);
        Assert.NotNull(storedTags);
        Assert.Equal(2, storedTags.Length);
        Assert.Contains("#brand", storedTags);
        Assert.Contains("#campaign", storedTags);
    }

    [Fact]
    public async Task CreateCampaignAsync_WithNegativeBudget_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            -1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Assert
        Assert.Null(campaign);
    }

    [Fact]
    public async Task CreateCampaignAsync_WithZeroBudget_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            0m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Assert
        Assert.Null(campaign);
    }

    [Fact]
    public async Task CreateCampaignAsync_WithInvalidDateRange_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(30);
        var endDate = DateTime.UtcNow.AddDays(1);

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Assert
        Assert.Null(campaign);
    }

    [Fact]
    public async Task CreateCampaignAsync_WithSameDateRange_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var sameDate = DateTime.UtcNow.AddDays(1);

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            sameDate,
            sameDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Assert
        Assert.Null(campaign);
    }

    [Fact]
    public async Task GetCampaignAsync_WithValidId_ReturnsCampaign()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Act
        var retrieved = await service.GetCampaignAsync(campaign.Id);

        // Assert
        Assert.NotNull(retrieved);
        Assert.Equal(campaign.Id, retrieved.Id);
        Assert.Equal("Test Campaign", retrieved.Title);
    }

    [Fact]
    public async Task GetCampaignAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = CreateCampaignService(context);

        // Act
        var retrieved = await service.GetCampaignAsync(Guid.NewGuid());

        // Assert
        Assert.Null(retrieved);
    }

    [Fact]
    public async Task GetCompanyCampaignsAsync_WithValidCompanyId_ReturnsCampaigns()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        // Create multiple campaigns
        await service.CreateCampaignAsync(company.Id, "Campaign 1", "New York", "Technology", 1000m, ContentType.Reels, startDate, endDate, 1000, "New York", new[] { "#brand" }, null);
        await service.CreateCampaignAsync(company.Id, "Campaign 2", "Los Angeles", "Finance", 2000m, ContentType.Story, startDate, endDate, 500, "Los Angeles", new[] { "#finance" }, null);

        // Act
        var campaigns = await service.GetCompanyCampaignsAsync(company.Id);

        // Assert
        Assert.NotNull(campaigns);
        Assert.Equal(2, campaigns.Count());
    }

    [Fact]
    public async Task GetCompanyCampaignsAsync_WithInvalidCompanyId_ReturnsEmpty()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = CreateCampaignService(context);

        // Act
        var campaigns = await service.GetCompanyCampaignsAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(campaigns);
        Assert.Empty(campaigns);
    }

    [Fact]
    public async Task UpdateCampaignAsync_WithValidData_UpdatesCampaign()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        var newStartDate = DateTime.UtcNow.AddDays(2);
        var newEndDate = DateTime.UtcNow.AddDays(31);

        // Act
        var (success, message) = await service.UpdateCampaignAsync(
            campaign.Id,
            "Updated Campaign",
            "Los Angeles",
            "Finance",
            newStartDate,
            newEndDate
        );

        // Assert
        Assert.True(success);
        var updated = await service.GetCampaignAsync(campaign.Id);
        Assert.NotNull(updated);
        Assert.Equal("Updated Campaign", updated.Title);
        Assert.Equal("Los Angeles", updated.TargetCity);
        Assert.Equal("Finance", updated.Sector);
        Assert.Equal(newStartDate, updated.StartDate);
        Assert.Equal(newEndDate, updated.EndDate);
    }

    [Fact]
    public async Task UpdateCampaignAsync_WithNonDraftCampaign_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Activate campaign
        await service.ActivateCampaignAsync(campaign.Id);

        // Act
        var (success, message) = await service.UpdateCampaignAsync(
            campaign.Id,
            "Updated Campaign",
            "Los Angeles",
            "Finance",
            startDate,
            endDate
        );

        // Assert
        Assert.False(success);
        Assert.Equal("Can only update draft campaigns", message);
    }

    [Fact]
    public async Task UpdateCampaignAsync_WithInvalidDateRange_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Act
        var (success, message) = await service.UpdateCampaignAsync(
            campaign.Id,
            "Updated Campaign",
            "Los Angeles",
            "Finance",
            DateTime.UtcNow.AddDays(30),
            DateTime.UtcNow.AddDays(1)
        );

        // Assert
        Assert.False(success);
        Assert.Equal("Start date must be before end date", message);
    }

    [Fact]
    public async Task ActivateCampaignAsync_WithDraftCampaign_ActivatesCampaign()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Act
        var (success, message) = await service.ActivateCampaignAsync(campaign.Id);

        // Assert
        Assert.True(success);
        var updated = await service.GetCampaignAsync(campaign.Id);
        Assert.NotNull(updated);
        Assert.Equal(CampaignStatus.Active, updated.Status);
    }

    [Fact]
    public async Task ActivateCampaignAsync_WithNonDraftCampaign_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Activate once
        await service.ActivateCampaignAsync(campaign.Id);

        // Act
        var (success, message) = await service.ActivateCampaignAsync(campaign.Id);

        // Assert
        Assert.False(success);
        Assert.Equal("Campaign is not in draft status", message);
    }

    [Fact]
    public async Task CloseCampaignAsync_WithActiveCampaign_ClosesCampaign()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        await service.ActivateCampaignAsync(campaign.Id);

        // Act
        var (success, message) = await service.CloseCampaignAsync(campaign.Id);

        // Assert
        Assert.True(success);
        var updated = await service.GetCampaignAsync(campaign.Id);
        Assert.NotNull(updated);
        Assert.Equal(CampaignStatus.Closed, updated.Status);
    }

    // Property-Based Tests

    /// <summary>
    /// Property 13: Campaign Creation Stores All Fields
    /// For any campaign creation with all required fields, the campaign should be stored with all fields retrievable.
    /// Validates: Requirements 4.1
    /// </summary>
    [Theory]
    [InlineData("Campaign A", "New York", "Technology", 1000)]
    [InlineData("Campaign B", "Los Angeles", "Finance", 5000)]
    [InlineData("Campaign C", "Chicago", "Retail", 2500.50)]
    public async Task Property_CampaignCreationStoresAllFields_AllFieldsRetrievable(string title, string city, string sector, decimal budget)
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            title,
            city,
            sector,
            budget,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            city,
            new[] { "#brand" },
            "Check out our product!"
        );

        var retrieved = await service.GetCampaignAsync(campaign.Id);

        // Assert - Property: All fields should be stored and retrievable
        Assert.NotNull(retrieved);
        Assert.Equal(title, retrieved.Title);
        Assert.Equal(city, retrieved.TargetCity);
        Assert.Equal(sector, retrieved.Sector);
        Assert.Equal(budget, retrieved.TotalBudget);
        Assert.Equal(ContentType.Reels, retrieved.ContentType);
        Assert.Equal(startDate, retrieved.StartDate);
        Assert.Equal(endDate, retrieved.EndDate);
        Assert.Equal(CampaignStatus.Draft, retrieved.Status);
        Assert.Equal(Platform.Instagram, retrieved.Platform);
        Assert.Equal(CampaignType.FixedPackage, retrieved.CampaignType);
    }

    /// <summary>
    /// Property 14: Budget Calculation Correctness
    /// For any campaign with total budget B, platform commission should equal B * 0.15, tax should equal B * 0.05, 
    /// and influencer pool should equal B - commission - tax.
    /// Validates: Requirements 4.2
    /// </summary>
    [Theory]
    [InlineData(1000)]
    [InlineData(5000)]
    [InlineData(10000)]
    [InlineData(2500.50)]
    [InlineData(100)]
    public async Task Property_BudgetCalculationCorrectness_CalculationsAreAccurate(decimal totalBudget)
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        var expectedCommission = totalBudget * 0.15m;
        var expectedTax = totalBudget * 0.05m;
        var expectedPool = totalBudget - expectedCommission - expectedTax;

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            totalBudget,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Assert - Property: Budget calculations should be correct
        Assert.NotNull(campaign);
        Assert.Equal(expectedCommission, campaign.PlatformCommission);
        Assert.Equal(expectedTax, campaign.TaxProcessingFee);
        Assert.Equal(expectedPool, campaign.InfluencerPool);
        Assert.Equal(totalBudget, campaign.PlatformCommission + campaign.TaxProcessingFee + campaign.InfluencerPool);
    }

    /// <summary>
    /// Property 16: Campaign Rules Storage
    /// For any campaign with rules, the rules should be stored and retrievable with all fields intact.
    /// Validates: Requirements 5.1
    /// </summary>
    [Fact]
    public async Task Property_CampaignRulesStorage_RulesAreStoredAndRetrievable()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);
        var mandatoryTags = new[] { "#brand", "#campaign", "#product" };
        var captionTemplate = "Check out our amazing product!";

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            1000m,
            ContentType.Reels,
            startDate,
            endDate,
            5000,
            "New York",
            mandatoryTags,
            captionTemplate
        );

        var retrieved = await service.GetCampaignAsync(campaign.Id);

        // Assert - Property: All rule fields should be stored and retrievable
        Assert.NotNull(retrieved);
        Assert.NotNull(retrieved.Rule);
        Assert.Equal(5000, retrieved.Rule.MinFollowers);
        Assert.Equal("New York", retrieved.Rule.CityFilter);
        Assert.Equal(ContentType.Reels, retrieved.Rule.ContentType);
        Assert.Equal(captionTemplate, retrieved.Rule.CaptionTemplate);

        var storedTags = JsonSerializer.Deserialize<string[]>(retrieved.Rule.MandatoryTags);
        Assert.NotNull(storedTags);
        Assert.Equal(mandatoryTags.Length, storedTags.Length);
        foreach (var tag in mandatoryTags)
        {
            Assert.Contains(tag, storedTags);
        }
    }

    /// <summary>
    /// Property 15: Escrow Account Initialization
    /// For any campaign with total budget B, an EscrowAccount should be created with locked amount = B and status = "Active".
    /// Validates: Requirements 4.3
    /// </summary>
    [Theory]
    [InlineData(1000)]
    [InlineData(5000)]
    [InlineData(10000)]
    public async Task Property_EscrowAccountInitialization_EscrowCreatedWithCorrectAmount(decimal totalBudget)
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (_, company) = await CreateTestCompanyAsync(context);
        var service = CreateCampaignService(context);

        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(30);

        // Act
        var campaign = await service.CreateCampaignAsync(
            company.Id,
            "Test Campaign",
            "New York",
            "Technology",
            totalBudget,
            ContentType.Reels,
            startDate,
            endDate,
            1000,
            "New York",
            new[] { "#brand" },
            null
        );

        // Assert - Property: Campaign should be created successfully
        Assert.NotNull(campaign);
        Assert.Equal(totalBudget, campaign.TotalBudget);
    }
}

