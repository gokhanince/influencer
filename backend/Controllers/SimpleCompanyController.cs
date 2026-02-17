using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

#nullable disable

namespace InfluencerAdvertiserPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Company")]
public class CompanyController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompanyController> _logger;
    
    // Temporary storage for team members (in production, use database)
    private static readonly Dictionary<Guid, List<Dictionary<string, object>>> _teamMembersStorage = new();
    
    // Temporary storage for notification preferences (in production, use database)
    private static readonly Dictionary<Guid, Dictionary<string, object>> _notificationStorage = new();
    
    // Temporary storage for billing information (in production, use database)
    private static readonly Dictionary<Guid, Dictionary<string, object>> _billingStorage = new();
    
    // Temporary storage for payment methods (in production, use database)
    private static readonly Dictionary<Guid, Dictionary<string, object>> _paymentStorage = new();

    public CompanyController(ApplicationDbContext context, ILogger<CompanyController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : Guid.Empty;
    }

    /// <summary>
    /// Get company profile
    /// </summary>
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .Include(cp => cp.User)
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            return Ok(new { 
                success = true, 
                data = new {
                    id = companyProfile.Id,
                    companyName = companyProfile.CompanyName,
                    sector = companyProfile.Sector,
                    city = companyProfile.City,
                    balance = companyProfile.Balance,
                    createdAt = companyProfile.CreatedAt,
                    email = companyProfile.User.Email
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company profile");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update company profile
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateCompanyProfileRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            companyProfile.CompanyName = request.companyName ?? companyProfile.CompanyName;
            companyProfile.Sector = request.sector ?? companyProfile.Sector;
            companyProfile.City = request.city ?? companyProfile.City;
            companyProfile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Profile updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating company profile");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get company campaigns
    /// </summary>
    [HttpGet("campaigns")]
    public async Task<IActionResult> GetCampaigns()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            var campaigns = await _context.Campaigns
                .Where(c => c.CompanyId == companyProfile.Id)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new {
                    id = c.Id,
                    title = c.Title,
                    description = c.Description,
                    targetCity = c.TargetCity,
                    sector = c.Sector,
                    totalBudget = c.TotalBudget,
                    contentType = c.ContentType.ToString(),
                    startDate = c.StartDate,
                    endDate = c.EndDate,
                    minFollowers = c.MinFollowers,
                    status = c.Status.ToString(),
                    createdAt = c.CreatedAt,
                    applicationsCount = _context.CampaignApplications.Count(ca => ca.CampaignId == c.Id)
                })
                .ToListAsync();

            return Ok(new { success = true, campaigns });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company campaigns");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Create campaign
    /// </summary>
    [HttpPost("campaigns")]
    public async Task<IActionResult> CreateCampaign([FromBody] CreateCampaignRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            // Basic validation
            if (string.IsNullOrWhiteSpace(request?.Title) ||
                request?.TotalBudget <= 0 ||
                DateTime.Parse(request?.StartDate) >= DateTime.Parse(request?.EndDate) ||
                request?.MinFollowers < 0)
            {
                return BadRequest(new { success = false, message = "Invalid campaign data" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            var campaign = new Campaign
            {
                Id = Guid.NewGuid(),
                CompanyId = companyProfile.Id,
                Title = request.Title,
                Description = request.Description ?? "",
                TargetCity = request.TargetCity ?? "",
                Sector = request.Sector ?? "",
                TotalBudget = request.TotalBudget,
                ContentType = Enum.Parse<ContentType>(request.ContentType),
                StartDate = DateTime.Parse(request.StartDate),
                EndDate = DateTime.Parse(request.EndDate),
                MinFollowers = request.MinFollowers,
                CityFilter = request.CityFilter ?? "",
                MandatoryTags = request.MandatoryTags ?? new string[] { "influencer" },
                CaptionTemplate = request.CaptionTemplate ?? "",
                Status = CampaignStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Campaigns.Add(campaign);
            await _context.SaveChangesAsync();

            return Ok(new { 
                success = true, 
                message = "Campaign created successfully",
                campaign = new {
                    id = campaign.Id,
                    title = campaign.Title,
                    status = campaign.Status.ToString(),
                    createdAt = campaign.CreatedAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get campaign by ID
    /// </summary>
    [HttpGet("campaigns/{id}")]
    public async Task<IActionResult> GetCampaign(string id)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            if (!Guid.TryParse(id, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            var campaign = await _context.Campaigns
                .Where(c => c.Id == campaignId && c.CompanyId == companyProfile.Id)
                .Include(c => c.Company)
                .FirstOrDefaultAsync();

            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            return Ok(new { 
                success = true, 
                campaign = new {
                    id = campaign.Id,
                    title = campaign.Title,
                    description = campaign.Description,
                    targetCity = campaign.TargetCity,
                    sector = campaign.Sector,
                    totalBudget = campaign.TotalBudget,
                    contentType = campaign.ContentType.ToString(),
                    startDate = campaign.StartDate,
                    endDate = campaign.EndDate,
                    minFollowers = campaign.MinFollowers,
                    status = campaign.Status.ToString(),
                    createdAt = campaign.CreatedAt,
                    updatedAt = campaign.UpdatedAt,
                    companyName = campaign.Company?.CompanyName ?? "",
                    applicationsCount = _context.CampaignApplications.Count(ca => ca.CampaignId == campaignId)
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get company settings profile
    /// </summary>
    [HttpGet("settings/profile")]
    public async Task<IActionResult> GetSettingsProfile()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .Include(cp => cp.User)
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            return Ok(new { 
                success = true, 
                data = new {
                    id = companyProfile.Id,
                    companyName = companyProfile.CompanyName,
                    brandName = companyProfile.CompanyName,
                    sector = companyProfile.Sector,
                    city = companyProfile.City,
                    description = "",
                    website = "",
                    instagram = "",
                    facebook = "",
                    linkedin = "",
                    companyType = _billingStorage.ContainsKey(companyProfile.Id) && _billingStorage[companyProfile.Id].ContainsKey("companyType") 
                        ? _billingStorage[companyProfile.Id]["companyType"].ToString() ?? ""
                        : "",
                    taxOffice = _billingStorage.ContainsKey(companyProfile.Id) && _billingStorage[companyProfile.Id].ContainsKey("taxOffice") 
                        ? _billingStorage[companyProfile.Id]["taxOffice"].ToString() ?? ""
                        : "",
                    taxId = _billingStorage.ContainsKey(companyProfile.Id) && _billingStorage[companyProfile.Id].ContainsKey("taxId") 
                        ? _billingStorage[companyProfile.Id]["taxId"].ToString() ?? ""
                        : "",
                    isEInvoiceTaxpayer = _billingStorage.ContainsKey(companyProfile.Id) && _billingStorage[companyProfile.Id].ContainsKey("isEInvoiceTaxpayer") 
                        ? Convert.ToBoolean(_billingStorage[companyProfile.Id]["isEInvoiceTaxpayer"])
                        : false,
                    billingAddress = _billingStorage.ContainsKey(companyProfile.Id) && _billingStorage[companyProfile.Id].ContainsKey("billingAddress") 
                        ? _billingStorage[companyProfile.Id]["billingAddress"].ToString() ?? ""
                        : "",
                    balance = companyProfile.Balance,
                    createdAt = companyProfile.CreatedAt,
                    email = companyProfile.User.Email,
                    notifications = _notificationStorage.ContainsKey(companyProfile.Id) 
                        ? (Dictionary<string, object>)_notificationStorage[companyProfile.Id] 
                        : new Dictionary<string, object> {
                            ["campaignApproved"] = true,
                            ["influencerApplied"] = true,
                            ["contentSubmitted"] = true,
                            ["paymentCompleted"] = true,
                            ["channel"] = "email"
                        },
                    teamMembers = _teamMembersStorage.ContainsKey(companyProfile.Id) 
                        ? _teamMembersStorage[companyProfile.Id].Cast<object>().ToArray()
                        : new object[0],
                    paymentMethods = _paymentStorage.ContainsKey(companyProfile.Id) 
                        ? (Dictionary<string, object>)_paymentStorage[companyProfile.Id]
                        : new Dictionary<string, object> {
                            ["iban"] = "TR** **** **** **** **** **** **",
                            ["ibanFull"] = "",
                            ["autoPaymentEnabled"] = false,
                            ["autoPaymentThreshold"] = 1000
                        }
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company settings profile");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update company settings profile
    /// </summary>
    [HttpPut("settings/profile")]
    public async Task<IActionResult> UpdateSettingsProfile([FromBody] UpdateCompanySettingsRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            companyProfile.CompanyName = request.companyName ?? companyProfile.CompanyName;
            companyProfile.Sector = request.sector ?? companyProfile.Sector;
            companyProfile.City = request.city ?? companyProfile.City;
            companyProfile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Profile updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating company settings profile");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get billing information
    /// </summary>
    [HttpGet("settings/billing")]
    public async Task<IActionResult> GetBillingInfo()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            return Ok(new { 
                success = true, 
                data = new {
                    companyType = "",
                    taxOffice = "",
                    taxId = "",
                    isEInvoiceTaxpayer = false,
                    billingAddress = "",
                    balance = companyProfile.Balance
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting billing info");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update billing information
    /// </summary>
    [HttpPut("settings/billing")]
    public async Task<IActionResult> UpdateBillingInfo([FromBody] UpdateBillingInfoRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            // Store billing information in temporary storage
            _billingStorage[companyProfile.Id] = new Dictionary<string, object>
            {
                ["companyType"] = request.companyType ?? "",
                ["taxOffice"] = request.taxOffice ?? "",
                ["taxId"] = request.taxId ?? "",
                ["isEInvoiceTaxpayer"] = request.isEInvoiceTaxpayer,
                ["billingAddress"] = request.billingAddress ?? ""
            };

            return Ok(new { success = true, message = "Billing information updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating billing information");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get payment methods
    /// </summary>
    [HttpGet("settings/payment")]
    public async Task<IActionResult> GetPaymentMethods()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            return Ok(new { 
                success = true, 
                data = _paymentStorage.ContainsKey(companyProfile.Id) 
                    ? (Dictionary<string, object>)_paymentStorage[companyProfile.Id]
                    : new Dictionary<string, object> {
                        ["iban"] = "TR** **** **** **** **** **** **",
                        ["ibanFull"] = "",
                        ["autoPaymentEnabled"] = false,
                        ["autoPaymentThreshold"] = 1000
                    }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting payment methods");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update payment methods
    /// </summary>
    [HttpPut("settings/payment")]
    public async Task<IActionResult> UpdatePaymentMethods([FromBody] UpdatePaymentMethodsRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            // Store payment methods in temporary storage
            _paymentStorage[companyProfile.Id] = new Dictionary<string, object>
            {
                ["iban"] = request.iban ?? "",
                ["ibanFull"] = request.ibanFull ?? "",
                ["autoPaymentEnabled"] = request.autoPaymentEnabled,
                ["autoPaymentThreshold"] = request.autoPaymentThreshold
            };

            return Ok(new { success = true, message = "Payment methods updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating payment methods");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update auto payment settings
    /// </summary>
    [HttpPut("settings/payment/auto")]
    public async Task<IActionResult> UpdateAutoPaymentSettings([FromBody] UpdateAutoPaymentRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            // Update auto payment settings in payment storage
            if (_paymentStorage.ContainsKey(companyProfile.Id))
            {
                _paymentStorage[companyProfile.Id]["autoPaymentEnabled"] = request.autoPaymentEnabled;
                _paymentStorage[companyProfile.Id]["autoPaymentThreshold"] = request.autoPaymentThreshold;
            }
            else
            {
                _paymentStorage[companyProfile.Id] = new Dictionary<string, object>
                {
                    ["iban"] = "TR** **** **** **** **** **** **",
                    ["ibanFull"] = "",
                    ["autoPaymentEnabled"] = request.autoPaymentEnabled,
                    ["autoPaymentThreshold"] = request.autoPaymentThreshold
                };
            }

            return Ok(new { success = true, message = "Auto payment settings updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating auto payment settings");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update notification preferences
    /// </summary>
    [HttpPut("settings/notifications")]
    public async Task<IActionResult> UpdateNotificationPreferences([FromBody] UpdateNotificationPreferencesRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            // Store notification preferences in temporary storage
            _notificationStorage[companyProfile.Id] = new Dictionary<string, object>
            {
                ["campaignApproved"] = request.campaignApproved,
                ["influencerApplied"] = request.influencerApplied,
                ["contentSubmitted"] = request.contentSubmitted,
                ["paymentCompleted"] = request.paymentCompleted,
                ["channel"] = request.channel ?? "email"
            };

            return Ok(new { success = true, message = "Notification preferences updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating notification preferences");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get transactions
    /// </summary>
    [HttpGet("settings/transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            return Ok(new { 
                success = true, 
                data = new {
                    recentTransactions = new object[0]
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transactions");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get team members
    /// </summary>
    [HttpGet("settings/team")]
    public async Task<IActionResult> GetTeamMembers()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            // Get team members from temporary storage
            var teamMembers = _teamMembersStorage.ContainsKey(companyProfile.Id) 
                ? _teamMembersStorage[companyProfile.Id] 
                : new List<Dictionary<string, object>>();

            return Ok(new { 
                success = true, 
                data = new {
                    teamMembers = teamMembers
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting team members");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Add team member
    /// </summary>
    [HttpPost("settings/team")]
    public async Task<IActionResult> AddTeamMember([FromBody] AddTeamMemberRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            // Initialize storage for this company if not exists
            if (!_teamMembersStorage.ContainsKey(companyProfile.Id))
            {
                _teamMembersStorage[companyProfile.Id] = new List<Dictionary<string, object>>();
            }

            // Add new team member
            var newMember = new Dictionary<string, object>
            {
                ["id"] = Guid.NewGuid().ToString(),
                ["name"] = request.name ?? "",
                ["email"] = request.email ?? "",
                ["role"] = request.role ?? "",
                ["department"] = request.department ?? "",
                ["joinedAt"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss")
            };

            _teamMembersStorage[companyProfile.Id].Add(newMember);

            return Ok(new { 
                success = true, 
                message = "Team member added successfully",
                member = newMember
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding team member");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Remove team member
    /// </summary>
    [HttpDelete("settings/team/{id}")]
    public async Task<IActionResult> RemoveTeamMember(string id)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            // Remove team member from temporary storage
            if (_teamMembersStorage.ContainsKey(companyProfile.Id))
            {
                var members = _teamMembersStorage[companyProfile.Id];
                var memberToRemove = members.FirstOrDefault(m => m["id"]?.ToString() == id);
                
                if (memberToRemove != null)
                {
                    members.Remove(memberToRemove);
                    return Ok(new { success = true, message = "Team member removed successfully" });
                }
            }

            return NotFound(new { success = false, message = "Team member not found" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing team member");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Delete campaign
    /// </summary>
    [HttpDelete("campaigns/{id}")]
    public async Task<IActionResult> DeleteCampaign(string id)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            if (!Guid.TryParse(id, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            var companyProfile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);

            if (companyProfile == null)
            {
                return NotFound(new { success = false, message = "Company profile not found" });
            }

            var campaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.Id == campaignId && c.CompanyId == companyProfile.Id);

            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            _context.Campaigns.Remove(campaign);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Campaign deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }
}

public class UpdateCompanyRequest
{
    public string? companyName { get; set; }
    public string? sector { get; set; }
    public string? city { get; set; }
}

public class UpdateCompanyProfileRequest
{
    public string? companyName { get; set; }
    public string? sector { get; set; }
    public string? city { get; set; }
}

public class UpdateCompanySettingsRequest
{
    public string? companyName { get; set; }
    public string? sector { get; set; }
    public string? city { get; set; }
    public string? description { get; set; }
    public string? website { get; set; }
    public string? instagram { get; set; }
    public string? facebook { get; set; }
    public string? linkedin { get; set; }
}

public class UpdateBillingInfoRequest
{
    public string? companyType { get; set; }
    public string? taxOffice { get; set; }
    public string? taxId { get; set; }
    public bool isEInvoiceTaxpayer { get; set; }
    public string? billingAddress { get; set; }
}

public class UpdatePaymentMethodsRequest
{
    public string? iban { get; set; }
    public string? ibanFull { get; set; }
    public bool autoPaymentEnabled { get; set; }
    public decimal autoPaymentThreshold { get; set; }
}

public class UpdateAutoPaymentRequest
{
    public bool autoPaymentEnabled { get; set; }
    public decimal autoPaymentThreshold { get; set; }
}

public class UpdateNotificationPreferencesRequest
{
    public bool campaignApproved { get; set; }
    public bool influencerApplied { get; set; }
    public bool contentSubmitted { get; set; }
    public bool paymentCompleted { get; set; }
    public string channel { get; set; } = "email";
}

public class AddTeamMemberRequest
{
    public string? name { get; set; }
    public string? email { get; set; }
    public string? role { get; set; }
    public string? department { get; set; }
}

public class CreateCampaignRequest
{
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string TargetCity { get; set; } = "";
    public string Sector { get; set; } = "";
    public decimal TotalBudget { get; set; }
    public string ContentType { get; set; } = "Post";
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public int MinFollowers { get; set; } = 1000;
    public string? CityFilter { get; set; }
    public string[]? MandatoryTags { get; set; }
    public string? CaptionTemplate { get; set; }
}
