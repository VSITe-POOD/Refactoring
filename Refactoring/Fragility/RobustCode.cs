namespace Refactoring.Fragility.Good;

/// <summary>
/// GOOD EXAMPLE - ROBUSTNESS: Using polymorphism and strategy pattern
/// </summary>
public interface ICustomerPricing
{
    decimal CalculateTotal(decimal amount);
}

public class RegularCustomerPricing : ICustomerPricing
{
    public decimal CalculateTotal(decimal amount) => amount;
}

public class PremiumCustomerPricing : ICustomerPricing
{
    public decimal CalculateTotal(decimal amount) => amount * 0.9m;
}

public class VipCustomerPricing : ICustomerPricing
{
    public decimal CalculateTotal(decimal amount) => amount * 0.8m;
}

public class PaymentCalculator
{
    private readonly ICustomerPricing _pricingStrategy;

    public PaymentCalculator(ICustomerPricing pricingStrategy)
    {
        _pricingStrategy = pricingStrategy;
    }

    public decimal CalculateTotal(decimal amount)
    {
        return _pricingStrategy.CalculateTotal(amount);
    }
}