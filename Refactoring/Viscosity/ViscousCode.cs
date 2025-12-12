namespace Refactoring.Viscosity.Bad;

/// <summary>
/// BAD EXAMPLE - VISCOSITY: Easier to do wrong thing than right thing
/// </summary>
public class UserService
{
    // No proper error handling, encourages quick-and-dirty fixes
    public void CreateUser(string name, string email)
    {
        var db = new SqlDatabase();
        db.ExecuteQuery($"INSERT INTO Users VALUES ('{name}', '{email}')"); // SQL injection!
    }
}

public class SqlDatabase
{
    public string ExecuteQuery(string query) => "data";
}