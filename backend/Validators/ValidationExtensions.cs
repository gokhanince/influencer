using System.ComponentModel.DataAnnotations;

namespace InfluencerAdvertiserPlatform.Validators;

public static class ValidationExtensions
{
    public static bool IsValidEmail(this string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public static bool IsStrongPassword(this string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return false;

        bool hasUpper = password.Any(char.IsUpper);
        bool hasLower = password.Any(char.IsLower);
        bool hasDigit = password.Any(char.IsDigit);
        bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        return hasUpper && hasLower && hasDigit && hasSpecial;
    }
}

public class StrongPasswordAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        if (value is not string password)
            return false;

        return password.IsStrongPassword();
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} must be at least 8 characters and contain uppercase, lowercase, digit, and special character.";
    }
}

public class ValidEmailAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        if (value is not string email)
            return false;

        return email.IsValidEmail();
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} is not a valid email address.";
    }
}
