namespace DesignPatterns.Console.Common;

public sealed class PatternRegistry
{
    public PatternRegistry()
        : this(
        [
            new AbstractFactoryExample(),
            new BuilderExample(),
            new FactoryMethodExample(),
            new PrototypeExample(),
            new SingletonExample(),
            new AdapterExample(),
            new BridgeExample(),
            new CompositeExample(),
            new DecoratorExample(),
            new FacadeExample(),
            new FlyweightExample(),
            new ProxyExample(),
            new ChainOfResponsibilityExample(),
            new CommandExample(),
            new InterpreterExample(),
            new IteratorExample(),
            new MediatorExample(),
            new MementoExample(),
            new ObserverExample(),
            new StateExample(),
            new StrategyExample(),
            new TemplateMethodExample(),
            new VisitorExample(),
            new SimpleFactoryExample(),
            new ResultExample(),
            new RepositoryExample(),
            new UnitOfWorkExample(),
            new SpecificationExample(),
            new CQRSExample(),
            new CacheAsideExample(),
            new RetryExample(),
            new CircuitBreakerExample(),
            new TimeoutExample(),
            new BulkheadExample(),
            new PublisherSubscriberExample(),
            new TransactionalOutboxExample(),
            new TransactionalInboxExample(),
            new SagaExample()
        ])
    {
    }

    public PatternRegistry(IEnumerable<IPatternExample> examples)
    {
        ArgumentNullException.ThrowIfNull(examples);
        var catalog = new List<IPatternExample>();
        foreach (var example in examples)
        {
            ArgumentNullException.ThrowIfNull(example.Name);
            var category = example.Category;
            if (!Enum.IsDefined(category))
            {
                throw new ArgumentException($"Pattern '{example.Name}' has an undefined category '{category}'.", nameof(examples));
            }

            if (catalog.Exists(registered => string.Equals(registered.Name, example.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException($"Duplicate pattern name '{example.Name}'.", nameof(examples));
            }

            catalog.Add(example);
        }

        All = catalog.AsReadOnly();
    }

    public IReadOnlyList<IPatternExample> All { get; }

    public IReadOnlyList<IPatternExample> GetByCategory(PatternCategory category)
    {
        return All.Where(example => example.Category == category).ToArray();
    }

    public IPatternExample? Find(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return All.FirstOrDefault(example => string.Equals(example.Name, name, StringComparison.OrdinalIgnoreCase));
    }
}
