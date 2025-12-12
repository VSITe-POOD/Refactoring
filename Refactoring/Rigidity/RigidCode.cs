namespace Refactoring.Rigidity.Bad;

/// <summary>
/// BAD EXAMPLE - RIGIDITY: Hard to change due to tight coupling
/// </summary>
public class OrderProcessor
{
    public void ProcessOrder(int orderId)
    {
        // Directly instantiating dependencies makes it rigid
        var database = new SqlDatabase();
        var emailService = new SmtpEmailService();
        var logger = new FileLogger();
        
        var order = database.GetOrder(orderId);
        database.SaveOrder(order);
        emailService.SendEmail("Order processed");
        logger.Log("Order " + orderId + " processed");
    }
}

// Supporting classes
public class SqlDatabase
{
    public object GetOrder(int id) => new object();
    public void SaveOrder(object order) { }
}

public class SmtpEmailService
{
    public void SendEmail(string message) { }
}

public class FileLogger
{
    public void Log(string message) { }
}