namespace Refactoring.Opacity;

/// <summary>
/// Demonstrates the difference between opaque and clear code
/// </summary>
public static class Run
{
    public static void Execute()
    {
        Console.WriteLine("--- OPACITY vs CLARITY ---");
        Console.WriteLine();

        var numbers = new List<int> { 1, 2, 3, 4, 5 };

        // BAD: Opaque - hard to understand
        Console.WriteLine("Bad Practice (Opaque):");
        var badProcessor = new Bad.DataProcessor();
        var badResult = badProcessor.Proc(numbers);
        Console.WriteLine($"  Result: {badResult}");
        Console.WriteLine("✗ Cryptic method and variable names (Proc, d, r)");
        Console.WriteLine("✗ Requires reading implementation to understand");
        Console.WriteLine("✗ Poor code readability");
        Console.WriteLine();

        // GOOD: Clear - self-documenting
        Console.WriteLine("Good Practice (Clear):");
        var goodProcessor = new Good.DataProcessor();
        var goodResult = goodProcessor.CalculateSumWithEvenNumbersDoubled(numbers);
        Console.WriteLine($"  Result: {goodResult}");
        
        var goodResultLinq = goodProcessor.CalculateSumWithEvenNumbersDoubledLinq(numbers);
        Console.WriteLine($"  Result (LINQ): {goodResultLinq}");
        Console.WriteLine("✓ Descriptive method and variable names");
        Console.WriteLine("✓ Self-documenting code");
        Console.WriteLine("✓ Clear intent and logic");
        Console.WriteLine();
    }
}