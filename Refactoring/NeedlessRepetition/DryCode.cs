namespace Refactoring.NeedlessRepetition.Good;

/// <summary>
/// GOOD EXAMPLE - DRY (Don't Repeat Yourself): Extract common logic
/// </summary>
public class ValidationService
{
    private static bool IsValidString(string value, int minLength = 5)
    {
        return !string.IsNullOrEmpty(value) && value.Length >= minLength;
    }

    public bool ValidateEmail(string email)
    {
        return IsValidString(email) && email.Contains("@");
    }

    public bool ValidateUsername(string username)
    {
        return IsValidString(username);
    }

    public bool ValidatePassword(string password)
    {
        return IsValidString(password, minLength: 8);
    }
}