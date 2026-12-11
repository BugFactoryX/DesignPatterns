namespace DesignPatterns.Tests.Behavioral;

public sealed class CommandTests
{
    [Fact]
    public void CommandsUndoInReverseExecutionOrder()
    {
        var buffer = new TextBuffer();
        var history = new CommandHistory();
        history.Execute(new AppendTextCommand(buffer, "Hello"));
        history.Execute(new AppendTextCommand(buffer, ", patterns!"));

        Assert.Equal("Hello, patterns!", buffer.Text);
        Assert.True(history.Undo());
        Assert.Equal("Hello", buffer.Text);
        Assert.True(history.Undo());
        Assert.Equal("", buffer.Text);
        Assert.False(history.Undo());
    }

    [Fact]
    public void UndoRejectsAnOutOfOrderEditWithoutLosingHistory()
    {
        var buffer = new TextBuffer();
        var history = new CommandHistory();
        history.Execute(new AppendTextCommand(buffer, "Hello"));
        buffer.Append("!");

        Assert.Throws<InvalidOperationException>(() => history.Undo());
        Assert.Equal("Hello!", buffer.Text);

        buffer.RemoveAppendedText(5, "!");

        Assert.True(history.Undo());
        Assert.Equal("", buffer.Text);
    }

    [Fact]
    public void ACommandCannotBeRecordedTwiceWithoutUndo()
    {
        var buffer = new TextBuffer();
        var history = new CommandHistory();
        var command = new AppendTextCommand(buffer, "Hello");
        history.Execute(command);

        Assert.Throws<InvalidOperationException>(() => history.Execute(command));
        Assert.Equal("Hello", buffer.Text);
    }
}
