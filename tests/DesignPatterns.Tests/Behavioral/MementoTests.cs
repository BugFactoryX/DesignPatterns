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
    public void SnapshotStringConcealsTheSavedTextAndCursor()
    {
        const string savedText = "Draft text";
        const int savedCursor = 3;
        var editor = new Editor();
        editor.ReplaceText(savedText);
        editor.MoveCursorTo(savedCursor);
        var snapshot = editor.Save();

        var description = snapshot.ToString();

        Assert.NotNull(description);
        Assert.DoesNotContain(savedText, description);
        Assert.DoesNotContain(FormattableString.Invariant($"{savedCursor}"), description);
    }

    [Fact]
    public void ReplacingTextWithNullPreservesEditorState()
    {
        var editor = new Editor();
        editor.ReplaceText("Draft text");
        editor.MoveCursorTo(3);

        var exception = Record.Exception(() => editor.ReplaceText(null!));

        Assert.Equal("Draft text", editor.Text);
        Assert.Equal(3, editor.Cursor);
        var error = Assert.IsType<ArgumentNullException>(exception);
        Assert.Equal("text", error.ParamName);
    }

    [Fact]
    public void ReplacingTextWithEmptyStringClearsTextAndCursor()
    {
        var editor = new Editor();
        editor.ReplaceText("Draft text");

        editor.ReplaceText(string.Empty);

        Assert.Empty(editor.Text);
        Assert.Equal(0, editor.Cursor);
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
