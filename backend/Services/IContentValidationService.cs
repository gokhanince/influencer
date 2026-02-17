using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IContentValidationService
{
    Task<(bool IsValid, string ValidationResult)> ValidateContentAsync(Guid applicationId, string postUrl, string screenshotUrl);
    bool ValidateMandatoryTags(string content, string[] mandatoryTags);
    bool ValidateBrandMention(string content, string brandName);
    bool ValidatePostingDateRange(DateTime postDate, DateTime startDate, DateTime endDate);
    bool ValidateContentType(ContentType submittedType, ContentType requiredType);
}
