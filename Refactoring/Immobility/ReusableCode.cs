namespace Refactoring.Immobility.Good;

/// <summary>
/// GOOD EXAMPLE - REUSABILITY: Separating concerns with clean architecture
/// </summary>
public interface IDataSource
{
    IEnumerable<object> GetData();
}

public interface IReportFormatter
{
    string Format(IEnumerable<object> data);
}

public class ReportGenerator
{
    private readonly IDataSource _dataSource;
    private readonly IReportFormatter _formatter;

    public ReportGenerator(IDataSource dataSource, IReportFormatter formatter)
    {
        _dataSource = dataSource;
        _formatter = formatter;
    }

    public string GenerateReport()
    {
        var data = _dataSource.GetData();
        return _formatter.Format(data);
    }
}