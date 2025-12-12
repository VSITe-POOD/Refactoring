namespace Refactoring.Immobility;

/// <summary>
/// Demonstrates the difference between immobile and reusable code
/// </summary>
public static class Run
{
    public static void Execute()
    {
        Console.WriteLine("--- IMMOBILITY vs REUSABILITY ---");
        Console.WriteLine();

        // BAD: Immobile - mixed concerns
        Console.WriteLine("Bad Practice (Immobile):");
        var badReportGenerator = new Bad.ReportGenerator();
        badReportGenerator.GenerateReport();
        Console.WriteLine("✗ Tightly coupled to SQL database");
        Console.WriteLine("✗ Mixed data access, business logic, and presentation");
        Console.WriteLine("✗ Cannot reuse in different contexts (web, API, different DB)");
        Console.WriteLine();

        // GOOD: Reusable - separated concerns
        Console.WriteLine("Good Practice (Reusable):");
        var dataSource = new MockDataSource();
        var formatter = new ConsoleReportFormatter();
        var goodReportGenerator = new Good.ReportGenerator(dataSource, formatter);
        var report = goodReportGenerator.GenerateReport();
        Console.WriteLine(report);
        Console.WriteLine("✓ Data source is abstracted and injectable");
        Console.WriteLine("✓ Formatting is separated from data retrieval");
        Console.WriteLine("✓ Easy to reuse with different data sources and formatters");
        Console.WriteLine();
    }
}

// Mock implementations for demonstration
internal class MockDataSource : Good.IDataSource
{
    public IEnumerable<object> GetData()
    {
        return new[] { "Order1", "Order2", "Order3" };
    }
}

internal class ConsoleReportFormatter : Good.IReportFormatter
{
    public string Format(IEnumerable<object> data)
    {
        return $"  === REPORT ===\n  {string.Join(", ", data)}";
    }
}