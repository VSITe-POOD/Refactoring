namespace Refactoring.Fragility.Bad;

/// <summary>
/// BAD EXAMPLE - FRAGILITY: Breaking in unexpected places when making changes
/// </summary>
public class PaymentCalculator
{
    public decimal CalculateTotal(string customerType, decimal amount)
    {
        // Changes to one customer type might break others
        if (customerType == "Regular")
            return amount;
        if (customerType == "Premium")
            return amount * 0.9m;
        if (customerType == "VIP")
            return amount * 0.8m;
        return amount;
    }
}