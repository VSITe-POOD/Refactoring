namespace Refactoring.NeedlessRepetition.Bad;

/// <summary>
/// BAD EXAMPLE - NEEDLESS REPETITION: Copy-pasted code
/// </summary>
public class ValidationService
{
    public bool ValidateEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return false;
        if (!email.Contains("@")) return false;
        if (email.Length < 5) return false;
        return true;
    }

    public bool ValidateUsername(string username)
    {
        if (string.IsNullOrEmpty(username)) return false;
        if (username.Length < 5) return false;
        return true;
    }

    public bool ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password)) return false;
        if (password.Length < 5) return false;
        return true;
    }
}