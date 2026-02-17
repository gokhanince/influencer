using InfluencerAdvertiserPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace InfluencerAdvertiserPlatform.Data;

public static class DbInitializer
{
public static void Initialize(ApplicationDbContext context)
{
    try
    {
        // For in-memory database, skip migrations
        try
        {
            context.Database.Migrate();
        }
        catch
        {
            // In-memory database doesn't support migrations
        }

        if (context.Users.Any())
            return;

        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@platform.com",
            PasswordHash = HashPassword("Admin@123456"),
            Role = UserRole.Admin,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var companyUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "company@example.com",
            PasswordHash = HashPassword("Company@123456"),
            Role = UserRole.Company,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var influencerUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "influencer@example.com",
            PasswordHash = HashPassword("Influencer@123456"),
            Role = UserRole.Influencer,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(adminUser, companyUser, influencerUser);

        var companyProfile = new CompanyProfile
        {
            Id = Guid.NewGuid(),
            UserId = companyUser.Id,
            CompanyName = "Tech Innovations Inc.",
            Sector = "Technology",
            City = "Istanbul",
            Balance = 50000,
            CreatedAt = DateTime.UtcNow
        };

        context.CompanyProfiles.Add(companyProfile);

        var influencerProfile = new InfluencerProfile
        {
            Id = Guid.NewGuid(),
            UserId = influencerUser.Id,
            Platform = Platform.Instagram,
            Username = "tech_influencer",
            FollowerCount = 150000,
            AvgViews = 25000,
            EngagementRate = 4.5m,
            City = "Istanbul",
            Niche = "Technology",
            Score = 8.5m,
            IsBlacklisted = false,
            CreatedAt = DateTime.UtcNow
        };

        context.InfluencerProfiles.Add(influencerProfile);

        context.SaveChanges();
    }
    catch (Exception ex)
    {
        // Log or handle initialization errors
        Console.WriteLine($"Database initialization error: {ex.Message}");
    }
}

    private static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}
