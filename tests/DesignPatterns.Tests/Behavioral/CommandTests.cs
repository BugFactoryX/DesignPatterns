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

    [Fact]
    public void NullTextDoesNotCreateAnUndoableEdit()
    {
        var buffer = new TextBuffer();
        var history = new CommandHistory();
        history.Execute(new AppendTextCommand(buffer, "Hello"));

        var exception = Assert.Throws<ArgumentNullException>(() => history.Execute(new AppendTextCommand(buffer, null!)));

        Assert.Equal("text", exception.ParamName);
        Assert.Equal("Hello", buffer.Text);
        Assert.True(history.Undo());
        Assert.Empty(buffer.Text);
        Assert.False(history.Undo());
    }

    [Fact]
    public void RemovingNullExpectedTextIsRejected()
    {
        var buffer = new TextBuffer();
        buffer.Append("Hello");

        var exception = Assert.Throws<ArgumentNullException>(() => buffer.RemoveAppendedText(5, null!));

        Assert.Equal("expectedText", exception.ParamName);
        Assert.Equal("Hello", buffer.Text);
    }

    [Fact]
    public void UndoRejectsNestedExecutionAndKeepsTheOriginalCommandForRetry()
    {
        var buffer = new TextBuffer();
        var history = new CommandHistory();
        var attemptNestedEdit = true;
        var command = new CallbackCommand(() => buffer.Append("A"), () =>
        {
            if (attemptNestedEdit)
            {
                history.Execute(new AppendTextCommand(buffer, "B"));
            }

            buffer.RemoveAppendedText(0, "A");
        });
        history.Execute(command);

        Assert.Throws<InvalidOperationException>(() => history.Undo());
        Assert.Equal("A", buffer.Text);

        attemptNestedEdit = false;
        Assert.True(history.Undo());
        Assert.Empty(buffer.Text);
        Assert.False(history.Undo());
    }

    [Fact]
    public void ExecutionRejectsNestedUndoWithoutRemovingAnEarlierEdit()
    {
        var buffer = new TextBuffer();
        var history = new CommandHistory();
        history.Execute(new AppendTextCommand(buffer, "A"));
        var command = new CallbackCommand(() => history.Undo(), () => { });

        Assert.Throws<InvalidOperationException>(() => history.Execute(command));

        Assert.Equal("A", buffer.Text);
        Assert.True(history.Undo());
        Assert.Empty(buffer.Text);
        Assert.False(history.Undo());
    }

    [Fact]
    public void MissingCommandLeavesHistoryAvailable()
    {
        var history = new CommandHistory();

        var failure = Assert.Throws<ArgumentNullException>(() => history.Execute(null!));

        Assert.Equal("command", failure.ParamName);
        Assert.False(history.Undo());
    }

    private sealed class CallbackCommand(Action execute, Action undo) : IEditorCommand
    {
        public void Execute() => execute();

        public void Undo() => undo();
    }
}
