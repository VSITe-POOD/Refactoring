namespace Refactoring.NeedlessComplexity.Good;

/// <summary>
/// GOOD EXAMPLE - SIMPLICITY: Keep it simple
/// </summary>
public record User(string Name, string Email);

public class UserFactory
{
    public User CreateUser(string name, string email)
    {
        return new User(name, email);
    }
}

// Or even simpler, just use the constructor directly:
// var user = new User("John", "john@example.com");