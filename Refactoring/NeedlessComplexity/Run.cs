namespace Refactoring.NeedlessComplexity;

/// <summary>
/// Demonstrates the difference between over-engineered and simple code
/// </summary>
public static class Run
{
    public static void Execute()
    {
        Console.WriteLine("--- NEEDLESS COMPLEXITY vs SIMPLICITY ---");
        Console.WriteLine();

        // BAD: Needlessly complex
        Console.WriteLine("Bad Practice (Over-engineered):");
        var builder = new Bad.ConcreteFactoryProviderBuilder<Bad.SimpleEntity>();
        var provider = builder.CreateFactoryProvider();
        var factory = provider.GetFactory();
        var entity = factory.Create();
        entity.Id = 1;
        entity.Name = "Example Entity";
        Console.WriteLine($"  Created entity through complex chain: {entity.Name} (ID: {entity.Id})");
        Console.WriteLine("✗ Multiple abstraction layers for simple task");
        Console.WriteLine("✗ Difficult to understand and maintain");
        Console.WriteLine("✗ Over-engineering (YAGNI violation)");
        Console.WriteLine();

        // GOOD: Simple and clear
        Console.WriteLine("Good Practice (Simple):");
        var userFactory = new Good.UserFactory();
        var user2 = userFactory.CreateUser("John Doe", "john@example.com");
        Console.WriteLine($"  Created user: {user2.Name} ({user2.Email})");
        
        // Or even simpler:
        var user3 = new Good.User("Jane Smith", "jane@example.com");
        Console.WriteLine($"  Created user directly: {user3.Name} ({user3.Email})");
        Console.WriteLine("✓ Simple, straightforward approach");
        Console.WriteLine("✓ Easy to understand and maintain");
        Console.WriteLine("✓ Follows YAGNI (You Aren't Gonna Need It)");
        Console.WriteLine();
    }
}