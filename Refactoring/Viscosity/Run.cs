namespace Refactoring.Viscosity;

/// <summary>
/// Demonstrates the difference between viscous and maintainable code
/// </summary>
public static class Run
{
    public static void Execute()
    {
        Console.WriteLine("--- VISCOSITY vs MAINTAINABILITY ---");
        Console.WriteLine();

        // BAD: Viscous - encourages bad practices
        Console.WriteLine("Bad Practice (Viscous):");
        var badUserService = new Bad.UserService();
        badUserService.CreateUser("John Doe", "john@example.com");
        Console.WriteLine("✗ No error handling");
        Console.WriteLine("✗ SQL injection vulnerability");
        Console.WriteLine("✗ Easier to copy-paste than do it right");
        Console.WriteLine();

        // GOOD: Maintainable - proper structure
        Console.WriteLine("Good Practice (Maintainable):");
        var repository = new MockUserRepository();
        var logger = new MockLogger();
        var goodUserService = new Good.UserService(repository, logger);
        
        try
        {
            goodUserService.CreateUserAsync("John Doe", "john@example.com").Wait();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Handled exception: {ex.Message}");
        }
        
        Console.WriteLine("✓ Proper error handling and validation");
        Console.WriteLine("✓ Uses parameterized queries (no SQL injection)");
        Console.WriteLine("✓ Easier to do the right thing");
        Console.WriteLine();
    }
}

// Mock implementations for demonstration
internal class MockUserRepository : Good.IUserRepository
{
    public Task CreateUserAsync(Good.User user)
    {
        Console.WriteLine($"  [MockRepository] Created user: {user.Name} ({user.Email})");
        return Task.CompletedTask;
    }
}

internal class MockLogger : Good.ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"  [MockLogger] {message}");
    }
}