namespace DesignPatterns.Console.Patterns.Creational.Builder;

public sealed class ComputerBuilder
{
    private const int DefaultMemoryGb = 8;
    private const int DefaultStorageGb = 256;

    private readonly string _processor;
    private int _memoryGb = DefaultMemoryGb;
    private int _storageGb = DefaultStorageGb;
    private bool _hasDedicatedGraphics;

    public ComputerBuilder(string processor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(processor);
        _processor = processor;
    }

    public ComputerBuilder WithMemory(int memoryGb)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(memoryGb);
        _memoryGb = memoryGb;
        return this;
    }

    public ComputerBuilder WithStorage(int storageGb)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(storageGb);
        _storageGb = storageGb;
        return this;
    }

    public ComputerBuilder WithDedicatedGraphics()
    {
        _hasDedicatedGraphics = true;
        return this;
    }

    public Computer Build() => new(_processor, _memoryGb, _storageGb, _hasDedicatedGraphics);
}
