namespace DesignPatterns.Console.Patterns.Creational.Builder;

public sealed class BuilderExample : ISynchronousPatternExample
{
    public string Name => "Builder";

    public string Description => "Assembles a configurable computer through named construction steps.";

    public PatternCategory Category => PatternCategory.Creational;

    public string Scenario => "Computer configuration";

    public void Run(Action<string> writeLine)
    {
        var office = new ComputerBuilder("Office CPU").Build();
        var workstation = new ComputerBuilder("Workstation CPU")
            .WithMemory(32)
            .WithStorage(1024)
            .WithDedicatedGraphics()
            .Build();

        foreach (var computer in new[] { office, workstation })
        {
            var graphics = computer.HasDedicatedGraphics ? "dedicated" : "integrated";
            writeLine($"{computer.Processor}: {computer.MemoryGb} GB RAM, {computer.StorageGb} GB storage, {graphics} graphics");
        }
    }
}
