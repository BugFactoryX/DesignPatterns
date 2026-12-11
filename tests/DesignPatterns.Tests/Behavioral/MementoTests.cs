namespace DesignPatterns.Tests.Behavioral;

public sealed class MementoTests
{
    [Fact]
    public void RestoreRecoversBothTextAndCursor()
    {
        var editor = new Editor();
        var history = new EditorHistory(editor);
        editor.ReplaceText("Draft");
        editor.MoveCursorTo(2);
        history.Save();
        editor.ReplaceText("Rewritten draft");

        var restored = history.RestoreLatest();

        Assert.True(restored);
        Assert.Equal("Draft", editor.Text);
        Assert.Equal(2, editor.Cursor);
    }

    [Fact]
    public void SnapshotCannotRestoreADifferentEditor()
    {
        var source = new Editor();
        source.ReplaceText("Draft");
        var snapshot = source.Save();
        var another = new Editor();

        Assert.Throws<ArgumentException>(() => another.Restore(snapshot));
        Assert.Empty(another.Text);
    }

    [Fact]
    public void EmptyHistoryHasNothingToRestore()
    {
        var editor = new Editor();
        editor.ReplaceText("Draft");
        var history = new EditorHistory(editor);

        var restored = history.RestoreLatest();

        Assert.False(restored);
        Assert.Equal("Draft", editor.Text);
    }
}
