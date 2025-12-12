namespace Refactoring.Rigidity.Good;

/// <summary>
/// GOOD EXAMPLE - FLEXIBILITY: Using dependency injection and interfaces
/// </summary>
public interface IDatabase
{
    object GetOrder(int id);
    void SaveOrder(object order);
}

public interface IEmailService
{
    void SendEmail(string message);
}

public interface ILogger
{
    void Log(string message);
}

public class OrderProcessor
{
    private readonly IDatabase _database;
    private readonly IEmailService _emailService;
    private readonly ILogger _logger;

    public OrderProcessor(IDatabase database, IEmailService emailService, ILogger logger)
    {
        _database = database;
        _emailService = emailService;
        _logger = logger;
    }

    public void ProcessOrder(int orderId)
    {
        var order = _database.GetOrder(orderId);
        _database.SaveOrder(order);
        _emailService.SendEmail("Order processed");
        _logger.Log($"Order {orderId} processed");
    }
}