namespace Signal;

/// <summary>The quit dialog, <c>ui/quit-dialog.ui</c>: Stay closes it, Leave ends the game.</summary>
partial class QuitDialogView : IPanel
{
    /// <inheritdoc/>
    public event Action? Dismissed;

    /// <summary>Leave was clicked.</summary>
    public event Action? Left;

    /// <inheritdoc/>
    public void Open()
    {
        Overlay.AddClass("open");
        Stay.Focus();
    }

    /// <inheritdoc/>
    public void Close() => Overlay.RemoveClass("open");

    partial void OnStayClicked() => Dismissed?.Invoke();

    partial void OnLeaveClicked() => Left?.Invoke();
}
