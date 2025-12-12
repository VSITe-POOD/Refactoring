namespace Refactoring.Fragility;

/// <summary>
/// Demonstrates the difference between fragile and robust code
/// </summary>
public static class Run
{
    public static void Execute()
    {
        Console.WriteLine("--- FRAGILITY vs ROBUSTNESS ---");
        Console.WriteLine();

        decimal amount = 100m;

        // BAD: Fragile - string-based conditionals
        Console.WriteLine("Bad Practice (Fragile):");
        var badCalculator = new Bad.PaymentCalculator();
        Console.WriteLine($"  Regular customer: ${badCalculator.CalculateTotal("Regular", amount)}");
        Console.WriteLine($"  Premium customer: ${badCalculator.CalculateTotal("Premium", amount)}");
        Console.WriteLine($"  VIP customer: ${badCalculator.CalculateTotal("VIP", amount)}");
        Console.WriteLine("✗ Adding new customer types requires modifying existing code");
        Console.WriteLine("✗ String matching is error-prone (typos, case sensitivity)");
        Console.WriteLine("✗ Violates Open/Closed Principle");
        Console.WriteLine();

        // GOOD: Robust - strategy pattern
        Console.WriteLine("Good Practice (Robust):");
        var regularCalc = new Good.PaymentCalculator(new Good.RegularCustomerPricing());
        var premiumCalc = new Good.PaymentCalculator(new Good.PremiumCustomerPricing());
        var vipCalc = new Good.PaymentCalculator(new Good.VipCustomerPricing());
        
        Console.WriteLine($"  Regular customer: ${regularCalc.CalculateTotal(amount)}");
        Console.WriteLine($"  Premium customer: ${premiumCalc.CalculateTotal(amount)}");
        Console.WriteLine($"  VIP customer: ${vipCalc.CalculateTotal(amount)}");
        Console.WriteLine("✓ New customer types added without modifying existing code");
        Console.WriteLine("✓ Type-safe, compiler-checked implementations");
        Console.WriteLine("✓ Follows Open/Closed Principle");
        Console.WriteLine();
    }
}