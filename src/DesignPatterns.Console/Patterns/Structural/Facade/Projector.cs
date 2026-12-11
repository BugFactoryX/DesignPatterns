namespace DesignPatterns.Console.Patterns.Structural.Facade;

public sealed class Projector
{
    public bool IsOn { get; private set; }

    public string? Input { get; private set; }

    public void TurnOn() => IsOn = true;

    public void SelectInput(string input)
    {
        if (!IsOn)
        {
            throw new InvalidOperationException("The projector is off.");
        }

        Input = input;
    }

    public void TurnOff()
    {
        IsOn = false;
        Input = null;
    }
}
