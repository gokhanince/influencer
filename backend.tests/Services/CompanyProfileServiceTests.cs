using Xunit;
using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Services;
using Moq;

namespace InfluencerAdvertiserPlatform.Tests.Services;

public class CompanyProfileServiceTests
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

    // Unit Tests

    [Fact]
    public async Task GetProfileAsync_WithValidUserId_ReturnsProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var result = await service.GetProfileAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(profile.Id, result.Id);
        Assert.Equal("Test Company", result.CompanyName);
        Assert.Equal("Technology", result.Sector);
        Assert.Equal("New York", result.City);
        Assert.Equal(0, result.Balance);
    }

    [Fact]
    public async Task GetProfileAsync_WithInvalidUserId_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var result = await service.GetProfileAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateProfileAsync_WithValidData_UpdatesProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.UpdateProfileAsync(user.Id, "Updated Company", "Finance", "Los Angeles");

        // Assert
        Assert.True(success);
        Assert.Equal("Profile updated successfully", message);

        var updatedProfile = await service.GetProfileAsync(user.Id);
        Assert.NotNull(updatedProfile);
        Assert.Equal("Updated Company", updatedProfile.CompanyName);
        Assert.Equal("Finance", updatedProfile.Sector);
        Assert.Equal("Los Angeles", updatedProfile.City);
        Assert.NotNull(updatedProfile.UpdatedAt);
    }

    [Fact]
    public async Task UpdateProfileAsync_WithInvalidUserId_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.UpdateProfileAsync(Guid.NewGuid(), "Updated Company", "Finance", "Los Angeles");

        // Assert
        Assert.False(success);
        Assert.Equal("Company profile not found", message);
    }

    [Fact]
    public async Task UpdateProfileAsync_CreatesAuditLog()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        await service.UpdateProfileAsync(user.Id, "Updated Company", "Finance", "Los Angeles");

        // Assert
        auditServiceMock.Verify(
            x => x.LogActionAsync(
                user.Id,
                "COMPANY_PROFILE_UPDATED",
                "CompanyProfile",
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                null),
            Times.Once);
    }

    [Fact]
    public async Task DepositAsync_WithPositiveAmount_IncreasesBalance()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.DepositAsync(user.Id, 1000);

        // Assert
        Assert.True(success);
        Assert.Equal("Deposit successful", message);

        var balance = await service.GetBalanceAsync(user.Id);
        Assert.Equal(1000, balance);
    }

    [Fact]
    public async Task DepositAsync_WithMultipleDeposits_AccumulatesBalance()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        await service.DepositAsync(user.Id, 1000);
        await service.DepositAsync(user.Id, 500);
        await service.DepositAsync(user.Id, 250);

        // Assert
        var balance = await service.GetBalanceAsync(user.Id);
        Assert.Equal(1750, balance);
    }

    [Fact]
    public async Task DepositAsync_WithZeroAmount_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.DepositAsync(user.Id, 0);

        // Assert
        Assert.False(success);
        Assert.Equal("Deposit amount must be greater than 0", message);
    }

    [Fact]
    public async Task DepositAsync_WithNegativeAmount_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.DepositAsync(user.Id, -100);

        // Assert
        Assert.False(success);
        Assert.Equal("Deposit amount must be greater than 0", message);
    }

    [Fact]
    public async Task DepositAsync_WithInvalidUserId_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.DepositAsync(Guid.NewGuid(), 1000);

        // Assert
        Assert.False(success);
        Assert.Equal("Company profile not found", message);
    }

    [Fact]
    public async Task DepositAsync_CreatesAuditLog()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        await service.DepositAsync(user.Id, 1000);

        // Assert
        auditServiceMock.Verify(
            x => x.LogActionAsync(
                user.Id,
                "DEPOSIT",
                "CompanyProfile",
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                null),
            Times.Once);
    }

    [Fact]
    public async Task GetBalanceAsync_WithValidUserId_ReturnsBalance()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        await service.DepositAsync(user.Id, 5000);
        var balance = await service.GetBalanceAsync(user.Id);

        // Assert
        Assert.Equal(5000, balance);
    }

    [Fact]
    public async Task GetBalanceAsync_WithInvalidUserId_ReturnsZero()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var balance = await service.GetBalanceAsync(Guid.NewGuid());

        // Assert
        Assert.Equal(0, balance);
    }

    [Fact]
    public async Task DepositAsync_WithDecimalAmount_PreservesDecimalPrecision()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        await service.DepositAsync(user.Id, 1000.50m);
        var balance = await service.GetBalanceAsync(user.Id);

        // Assert
        Assert.Equal(1000.50m, balance);
    }

    [Fact]
    public async Task UpdateProfileAsync_WithEmptyStrings_UpdatesProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act - Update with empty strings (should still work as they're not null)
        var (success, message) = await service.UpdateProfileAsync(user.Id, "", "", "");

        // Assert
        Assert.True(success);
        var updatedProfile = await service.GetProfileAsync(user.Id);
        Assert.NotNull(updatedProfile);
        Assert.Equal("", updatedProfile.CompanyName);
        Assert.Equal("", updatedProfile.Sector);
        Assert.Equal("", updatedProfile.City);
    }

    // Property-Based Tests

    /// <summary>
    /// Property 6: Company Profile Initial State
    /// For any company user registration, a CompanyProfile should be created with initial balance of 0.
    /// Validates: Requirements 2.1
    /// </summary>
    [Fact]
    public async Task Property_CompanyProfileInitialState_BalanceIsZero()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var retrievedProfile = await service.GetProfileAsync(user.Id);

        // Assert - Property: Initial balance should always be 0
        Assert.NotNull(retrievedProfile);
        Assert.Equal(0, retrievedProfile.Balance);
    }

    /// <summary>
    /// Property 7: Profile Updates Persist
    /// For any profile update, the new values should be persisted and retrievable, and an audit log entry should be created.
    /// Validates: Requirements 2.2
    /// </summary>
    [Theory]
    [InlineData("Company A", "Tech", "NYC")]
    [InlineData("Company B", "Finance", "LA")]
    [InlineData("Company C", "Retail", "Chicago")]
    public async Task Property_ProfileUpdatesPersist_ValuesAreRetrievable(string name, string sector, string city)
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        await service.UpdateProfileAsync(user.Id, name, sector, city);
        var retrievedProfile = await service.GetProfileAsync(user.Id);

        // Assert - Property: Updated values should be persisted and retrievable
        Assert.NotNull(retrievedProfile);
        Assert.Equal(name, retrievedProfile.CompanyName);
        Assert.Equal(sector, retrievedProfile.Sector);
        Assert.Equal(city, retrievedProfile.City);
        Assert.NotNull(retrievedProfile.UpdatedAt);
    }

    /// <summary>
    /// Property 8: Profile Retrieval Contains All Fields
    /// For any company profile, retrieving it should return all required fields (name, sector, city, balance).
    /// Validates: Requirements 2.3
    /// </summary>
    [Fact]
    public async Task Property_ProfileRetrievalContainsAllFields_AllFieldsPresent()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        // Act
        var retrievedProfile = await service.GetProfileAsync(user.Id);

        // Assert - Property: All required fields should be present
        Assert.NotNull(retrievedProfile);
        Assert.NotEqual(Guid.Empty, retrievedProfile.Id);
        Assert.NotEqual(Guid.Empty, retrievedProfile.UserId);
        Assert.NotNull(retrievedProfile.CompanyName);
        Assert.NotNull(retrievedProfile.Sector);
        Assert.NotNull(retrievedProfile.City);
        Assert.True(retrievedProfile.Balance >= 0);
        Assert.NotEqual(default(DateTime), retrievedProfile.CreatedAt);
    }

    /// <summary>
    /// Property 9: Deposit Increases Balance
    /// For any company with initial balance B, depositing amount A should result in new balance B + A.
    /// Validates: Requirements 2.4
    /// </summary>
    [Theory]
    [InlineData(100)]
    [InlineData(500)]
    [InlineData(1000)]
    [InlineData(5000.50)]
    [InlineData(0.01)]
    public async Task Property_DepositIncreasesBalance_BalanceEqualsInitialPlusDelta(decimal depositAmount)
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        var initialBalance = await service.GetBalanceAsync(user.Id);

        // Act
        await service.DepositAsync(user.Id, depositAmount);
        var newBalance = await service.GetBalanceAsync(user.Id);

        // Assert - Property: New balance should equal initial balance + deposit amount
        Assert.Equal(initialBalance + depositAmount, newBalance);
    }

    /// <summary>
    /// Property 9 Extended: Multiple Deposits Accumulate Correctly
    /// For any sequence of deposits, the final balance should equal the sum of all deposits.
    /// Validates: Requirements 2.4
    /// </summary>
    [Fact]
    public async Task Property_MultipleDepositsAccumulate_BalanceEqualsSum()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestCompanyAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new CompanyProfileService(context, auditServiceMock.Object);

        var deposits = new[] { 100m, 250m, 500m, 1000m, 50.75m };
        var expectedTotal = deposits.Sum();

        // Act
        foreach (var amount in deposits)
        {
            await service.DepositAsync(user.Id, amount);
        }
        var finalBalance = await service.GetBalanceAsync(user.Id);

        // Assert - Property: Final balance should equal sum of all deposits
        Assert.Equal(expectedTotal, finalBalance);
    }
}
