namespace Refactoring.NeedlessComplexity.Bad;

/// <summary>
/// BAD EXAMPLE - NEEDLESS COMPLEXITY: Over-engineering
/// </summary>
public interface IFactory<T>
{
    T Create();
}

public interface IFactoryProvider<T>
{
    IFactory<T> GetFactory();
}

public abstract class AbstractFactoryProviderBuilderBase<T> where T : new()
{
    public abstract IFactoryProvider<T> CreateFactoryProvider();
}

public class ConcreteFactoryProviderBuilder<T> : AbstractFactoryProviderBuilderBase<T> where T : new()
{
    public override IFactoryProvider<T> CreateFactoryProvider()
    {
        return new ConcreteFactoryProvider<T>();
    }
}

public class ConcreteFactoryProvider<T> : IFactoryProvider<T> where T : new()
{
    public IFactory<T> GetFactory()
    {
        return new ConcreteFactory<T>();
    }
}

public class ConcreteFactory<T> : IFactory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}

// Simple class that can be created by the factory
public class SimpleEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

// All this just to create a simple object!