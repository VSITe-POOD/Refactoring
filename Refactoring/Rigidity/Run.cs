namespace Refactoring.Rigidity;

/// <summary>
/// Demonstrates the difference between rigid and flexible code
/// </summary>
public static class Run
{
    public static void Execute()
    {
        Console.WriteLine("--- RIGIDITY vs FLEXIBILITY ---");
        Console.WriteLine();

        // BAD: Rigid - tightly coupled dependencies
        Console.WriteLine("Bad Practice (Rigid):");
        var badOrderProcessor = new Bad.OrderProcessor();
        badOrderProcessor.ProcessOrder(123);
        Console.WriteLine("✗ OrderProcessor is tightly coupled to specific implementations");
        Console.WriteLine("✗ Cannot easily swap database, email, or logging implementations");
        Console.WriteLine("✗ Difficult to unit test without hitting real dependencies");
        Console.WriteLine();

        // GOOD: Flexible - dependency injection
        Console.WriteLine("Good Practice (Flexible):");
        var database = new MockDatabase();
        var emailService = new MockEmailService();
        var logger = new MockLogger();
        var goodOrderProcessor = new Good.OrderProcessor(database, emailService, logger);
        goodOrderProcessor.ProcessOrder(123);
        Console.WriteLine("✓ OrderProcessor uses dependency injection");
        Console.WriteLine("✓ Easy to swap implementations via interfaces");
        Console.WriteLine("✓ Fully testable with mock implementations");
        Console.WriteLine();
    }
}

// Mock implementations for demonstration
internal class MockDatabase : Good.IDatabase
{
    public object GetOrder(int id)
    {
        Console.WriteLine($"  [MockDatabase] Retrieved order {id}");
        return new { OrderId = id };
    }

    public void SaveOrder(object order)
    {
        Console.WriteLine($"  [MockDatabase] Saved order");
    }
}

internal class MockEmailService : Good.IEmailService
{
    public void SendEmail(string message)
    {
        Console.WriteLine($"  [MockEmailService] Email sent: {message}");
    }
}

internal class MockLogger : Good.ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"  [MockLogger] Log: {message}");
    }
}