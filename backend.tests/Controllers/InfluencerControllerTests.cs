using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using InfluencerAdvertiserPlatform.Controllers;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace InfluencerAdvertiserPlatform.Tests.Controllers;

public class InfluencerControllerTests
{
    private InfluencerController CreateControllerWithUser(Guid userId, Mock<IInfluencerProfileService> servicesMock)
    {
        var loggerMock = new Mock<ILogger<InfluencerController>>();
        var controller = new InfluencerController(servicesMock.Object, loggerMock.Object);

        // Set up user claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, "test@example.com"),
            new Claim(ClaimTypes.Role, "Influencer")
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var principal = new ClaimsPrincipal(identity);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        return controller;
    }

    private InfluencerProfile CreateTestProfile(Guid userId)
    {
        return new InfluencerProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Platform = Platform.Instagram,
            Username = "test_influencer",
            FollowerCount = 10000,
            AvgViews = 5000,
            EngagementRate = 5.5m,
            City = "New York",
            Niche = "Fashion",
            Score = 45.5m,
            IsBlacklisted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Unit Tests

    [Fact]
    public async Task GetProfile_WithValidUser_ReturnsOkWithProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var profile = CreateTestProfile(userId);
        var servicesMock = new Mock<IInfluencerProfileService>();
        servicesMock.Setup(s => s.GetProfileAsync(userId)).ReturnsAsync(profile);

        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.GetProfile();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        servicesMock.Verify(s => s.GetProfileAsync(userId), Times.Once);
    }

    [Fact]
    public async Task GetProfile_WithInvalidUser_ReturnsUnauthorized()
    {
        // Arrange
        var servicesMock = new Mock<IInfluencerProfileService>();
        var loggerMock = new Mock<ILogger<InfluencerController>>();
        var controller = new InfluencerController(servicesMock.Object, loggerMock.Object);

        // Set up controller without user claims
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
        };

        // Act
        var result = await controller.GetProfile();

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.NotNull(unauthorizedResult.Value);
    }

    [Fact]
    public async Task GetProfile_WithNonexistentProfile_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var servicesMock = new Mock<IInfluencerProfileService>();
        servicesMock.Setup(s => s.GetProfileAsync(userId)).ReturnsAsync((InfluencerProfile?)null);

        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.GetProfile();

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithValidData_ReturnsOkWithUpdatedProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var profile = CreateTestProfile(userId);
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = 8.5m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        servicesMock.Setup(s => s.UpdateProfileAsync(
            userId, 
            request.Username, 
            request.FollowerCount, 
            request.AvgViews, 
            request.EngagementRate, 
            request.City, 
            request.Niche))
            .ReturnsAsync((true, "Profile updated successfully"));

        var updatedProfile = CreateTestProfile(userId);
        updatedProfile.Username = request.Username;
        updatedProfile.FollowerCount = request.FollowerCount;
        updatedProfile.AvgViews = request.AvgViews;
        updatedProfile.EngagementRate = request.EngagementRate;
        updatedProfile.City = request.City;
        updatedProfile.Niche = request.Niche;

        servicesMock.Setup(s => s.GetProfileAsync(userId)).ReturnsAsync(updatedProfile);

        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        servicesMock.Verify(s => s.UpdateProfileAsync(
            userId, 
            request.Username, 
            request.FollowerCount, 
            request.AvgViews, 
            request.EngagementRate, 
            request.City, 
            request.Niche), Times.Once);
    }

    [Fact]
    public async Task UpdateProfile_WithMissingUsername_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = null,
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = 8.5m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithMissingCity_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = 8.5m,
            City = null,
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithMissingNiche_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = 8.5m,
            City = "Los Angeles",
            Niche = null
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithNegativeFollowerCount_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = -100,
            AvgViews = 7500,
            EngagementRate = 8.5m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithNegativeAvgViews_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = -100,
            EngagementRate = 8.5m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithNegativeEngagementRate_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = -1m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithEngagementRateOver100_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = 150m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithServiceError_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = 8.5m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        servicesMock.Setup(s => s.UpdateProfileAsync(
            userId, 
            request.Username, 
            request.FollowerCount, 
            request.AvgViews, 
            request.EngagementRate, 
            request.City, 
            request.Niche))
            .ReturnsAsync((false, "Profile not found"));

        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateProfile_WithValidData_ReturnsProfileWithAllFields()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var profile = CreateTestProfile(userId);
        var request = new UpdateInfluencerProfileRequest
        {
            Username = "updated_influencer",
            FollowerCount = 15000,
            AvgViews = 7500,
            EngagementRate = 8.5m,
            City = "Los Angeles",
            Niche = "Beauty"
        };

        var servicesMock = new Mock<IInfluencerProfileService>();
        servicesMock.Setup(s => s.UpdateProfileAsync(
            userId, 
            request.Username, 
            request.FollowerCount, 
            request.AvgViews, 
            request.EngagementRate, 
            request.City, 
            request.Niche))
            .ReturnsAsync((true, "Profile updated successfully"));

        var updatedProfile = CreateTestProfile(userId);
        updatedProfile.Username = request.Username;
        updatedProfile.FollowerCount = request.FollowerCount;
        updatedProfile.AvgViews = request.AvgViews;
        updatedProfile.EngagementRate = request.EngagementRate;
        updatedProfile.City = request.City;
        updatedProfile.Niche = request.Niche;
        updatedProfile.UpdatedAt = DateTime.UtcNow;

        servicesMock.Setup(s => s.GetProfileAsync(userId)).ReturnsAsync(updatedProfile);

        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.UpdateProfile(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        
        // Verify the response contains all profile fields
        var responseType = okResult.Value?.GetType();
        Assert.NotNull(responseType);
        Assert.True(responseType.GetProperty("profile") != null);
    }

    [Fact]
    public async Task GetProfile_ReturnsProfileWithScore()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var profile = CreateTestProfile(userId);
        profile.Score = 75.5m;

        var servicesMock = new Mock<IInfluencerProfileService>();
        servicesMock.Setup(s => s.GetProfileAsync(userId)).ReturnsAsync(profile);

        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.GetProfile();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        
        // Verify score is included in response
        var responseType = okResult.Value?.GetType();
        Assert.NotNull(responseType);
        var scoreProperty = responseType.GetProperty("score");
        Assert.NotNull(scoreProperty);
    }

    [Fact]
    public async Task GetProfile_ReturnsBlacklistStatus()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var profile = CreateTestProfile(userId);
        profile.IsBlacklisted = true;

        var servicesMock = new Mock<IInfluencerProfileService>();
        servicesMock.Setup(s => s.GetProfileAsync(userId)).ReturnsAsync(profile);

        var controller = CreateControllerWithUser(userId, servicesMock);

        // Act
        var result = await controller.GetProfile();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        
        // Verify isBlacklisted is included in response
        var responseType = okResult.Value?.GetType();
        Assert.NotNull(responseType);
        var blacklistProperty = responseType.GetProperty("isBlacklisted");
        Assert.NotNull(blacklistProperty);
    }
}
