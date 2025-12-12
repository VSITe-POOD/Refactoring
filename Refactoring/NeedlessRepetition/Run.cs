namespace Refactoring.NeedlessRepetition;

/// <summary>
/// Demonstrates the difference between repetitive and DRY code
/// </summary>
public static class Run
{
    public static void Execute()
    {
        Console.WriteLine("--- NEEDLESS REPETITION vs DRY (Don't Repeat Yourself) ---");
        Console.WriteLine();

        string email = "test@example.com";
        string username = "testuser";
        string password = "password123";

        // BAD: Needless repetition
        Console.WriteLine("Bad Practice (Repetitive):");
        var badValidator = new Bad.ValidationService();
        Console.WriteLine($"  Email valid: {badValidator.ValidateEmail(email)}");
        Console.WriteLine($"  Username valid: {badValidator.ValidateUsername(username)}");
        Console.WriteLine($"  Password valid: {badValidator.ValidatePassword(password)}");
        Console.WriteLine("✗ Duplicated validation logic");
        Console.WriteLine("✗ Changes must be made in multiple places");
        Console.WriteLine("✗ Increases chance of bugs and inconsistencies");
        Console.WriteLine();

        // GOOD: DRY principle
        Console.WriteLine("Good Practice (DRY):");
        var goodValidator = new Good.ValidationService();
        Console.WriteLine($"  Email valid: {goodValidator.ValidateEmail(email)}");
        Console.WriteLine($"  Username valid: {goodValidator.ValidateUsername(username)}");
        Console.WriteLine($"  Password valid: {goodValidator.ValidatePassword(password)}");
        Console.WriteLine("✓ Common logic extracted to helper method");
        Console.WriteLine("✓ Single source of truth for validation rules");
        Console.WriteLine("✓ Easy to maintain and modify");
        Console.WriteLine();
    }
}