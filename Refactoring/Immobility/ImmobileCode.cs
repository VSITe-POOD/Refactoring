namespace Refactoring.Immobility.Bad;

/// <summary>
/// BAD EXAMPLE - IMMOBILITY: Hard to reuse in other projects
/// </summary>
public class ReportGenerator
{
    // Tightly coupled to specific database and UI framework
    public void GenerateReport()
    {
        var db = new SqlDatabase();
        var data = db.ExecuteQuery("SELECT * FROM Orders");
        
        // Mixed concerns: data access, business logic, and presentation
        Console.WriteLine("=== REPORT ===");
        Console.WriteLine(data);
        // System.Windows.Forms.MessageBox.Show("Report generated!");
    }
}

public class SqlDatabase
{
    public string ExecuteQuery(string query) => "data";
}