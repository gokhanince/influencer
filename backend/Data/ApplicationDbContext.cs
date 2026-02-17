using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<CompanyProfile> CompanyProfiles { get; set; }
    public DbSet<InfluencerProfile> InfluencerProfiles { get; set; }
    public DbSet<SocialAccount> SocialAccounts { get; set; }
    public DbSet<PricingSettings> PricingSettings { get; set; }
    public DbSet<PayoutSettings> PayoutSettings { get; set; }
    public DbSet<Campaign> Campaigns { get; set; }
    public DbSet<CampaignRule> CampaignRules { get; set; }
    public DbSet<CampaignApplication> CampaignApplications { get; set; }
    public DbSet<ContentSubmission> ContentSubmissions { get; set; }
    public DbSet<EscrowAccount> EscrowAccounts { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Complaint> Complaints { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // CompanyProfile configuration
        modelBuilder.Entity<CompanyProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithOne(u => u.CompanyProfile)
                .HasForeignKey<CompanyProfile>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Sector).IsRequired().HasMaxLength(100);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Balance).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // InfluencerProfile configuration
        modelBuilder.Entity<InfluencerProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithOne(u => u.InfluencerProfile)
                .HasForeignKey<InfluencerProfile>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Platform).IsRequired();
            entity.Property(e => e.Username).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FollowerCount).IsRequired();
            entity.Property(e => e.AvgViews).IsRequired();
            entity.Property(e => e.EngagementRate).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Niche).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Score).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.IsBlacklisted).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // Campaign configuration
        modelBuilder.Entity<Campaign>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Campaigns)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Platform).IsRequired();
            entity.Property(e => e.TargetCity).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Sector).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TotalBudget).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.PlatformCommission).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.TaxProcessingFee).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.InfluencerPool).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.CampaignType).IsRequired();
            entity.Property(e => e.ContentType).IsRequired();
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // CampaignRule configuration
        modelBuilder.Entity<CampaignRule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Campaign)
                .WithOne(c => c.Rule)
                .HasForeignKey<CampaignRule>(e => e.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.MinFollowers).IsRequired();
            entity.Property(e => e.CityFilter).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ContentType).IsRequired();
            entity.Property(e => e.MandatoryTags).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // CampaignApplication configuration
        modelBuilder.Entity<CampaignApplication>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Campaign)
                .WithMany(c => c.Applications)
                .HasForeignKey(e => e.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Influencer)
                .WithMany(i => i.Applications)
                .HasForeignKey(e => e.InfluencerId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.OfferedPrice).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.AppliedAt).IsRequired();
        });

        // ContentSubmission configuration
        modelBuilder.Entity<ContentSubmission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Application)
                .WithMany(a => a.Submissions)
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.PostUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ScreenshotUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.SubmittedAt).IsRequired();
            entity.Property(e => e.ApprovalStatus).IsRequired();
            entity.Property(e => e.ValidationResult).IsRequired();
        });

        // EscrowAccount configuration
        modelBuilder.Entity<EscrowAccount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Campaign)
                .WithOne(c => c.EscrowAccount)
                .HasForeignKey<EscrowAccount>(e => e.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.LockedAmount).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.ReleasedAmount).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Influencer)
                .WithMany(i => i.Payments)
                .HasForeignKey(e => e.InfluencerId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.ContentSubmission)
                .WithOne(c => c.Payment)
                .HasForeignKey<Payment>(e => e.ContentSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Amount).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // SocialAccount configuration
        modelBuilder.Entity<SocialAccount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithMany(u => u.SocialAccounts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Platform).IsRequired();
            entity.Property(e => e.PlatformUserId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(255);
            entity.Property(e => e.AccessToken).IsRequired();
            entity.Property(e => e.RefreshToken).IsRequired();
            entity.Property(e => e.TokenExpiresAt).IsRequired();
            entity.Property(e => e.ProfileImageUrl).HasMaxLength(500);
            entity.Property(e => e.FollowersCount).IsRequired();
            entity.Property(e => e.AverageViews).IsRequired();
            entity.Property(e => e.EngagementRate).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.ConnectedAt).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // PricingSettings configuration
        modelBuilder.Entity<PricingSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithOne(u => u.PricingSettings)
                .HasForeignKey<PricingSettings>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.StoryPrice).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.ReelPrice).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.PostPrice).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.PackagePrice).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.OwnsOne(e => e.Availability, a =>
            {
                a.WithOwner().HasForeignKey("PricingSettingsId");
            });
        });

        // PayoutSettings configuration
        modelBuilder.Entity<PayoutSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<PayoutSettings>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.IBAN).IsRequired().HasMaxLength(34);
            entity.Property(e => e.BankName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.AccountHolder).IsRequired().HasMaxLength(255);
            entity.Property(e => e.SwiftCode).HasMaxLength(11);
            entity.Property(e => e.BankAddress).HasMaxLength(500);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(255);
            entity.Property(e => e.EntityType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Timestamp).IsRequired();
            entity.HasIndex(e => e.Timestamp);
        });

        // Complaint configuration
        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Campaign)
                .WithMany()
                .HasForeignKey(e => e.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Reason).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.HasIndex(e => e.Status);
        });
    }
}
