namespace Refactoring.Viscosity.Good;

/// <summary>
/// GOOD EXAMPLE - MAINTAINABILITY: Proper abstractions and error handling
/// </summary>
public interface IUserRepository
{
    Task CreateUserAsync(User user);
}

public interface ILogger
{
    void Log(string message);
}

public record User(string Name, string Email);

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly ILogger _logger;

    public UserService(IUserRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task CreateUserAsync(string name, string email)
    {
        try
        {
            ArgumentException.ThrowIfNullOrEmpty(name);
            ArgumentException.ThrowIfNullOrEmpty(email);

            var user = new User(name, email);
            await _repository.CreateUserAsync(user);
            
            _logger.Log($"User created: {email}");
        }
        catch (Exception ex)
        {
            _logger.Log($"Error creating user: {ex.Message}");
            throw;
        }
    }
}