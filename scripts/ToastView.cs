namespace Signal;

/// <summary>
/// A note at the top right, <c>ui/toast.ui</c>: it slides in with a message, by the class
/// <c>shown</c>, and out again three seconds later. A message shown while one is up replaces it and
/// stays its own three seconds.
/// </summary>
partial class ToastView
{
    /// <summary>How long a message stays.</summary>
    private static readonly TimeSpan Staying = TimeSpan.FromSeconds(3);

    /// <summary>How many messages have been shown, so only the last takes the note away.</summary>
    private int _shown;

    /// <summary>Shows <paramref name="message"/> for three seconds.</summary>
    public void Show(string message) => _ = ShowFor(message);

    private async Task ShowFor(string message)
    {
        int mine = ++_shown;
        Message.Text = message;
        Note.AddClass("shown");
        await Task.Delay(Staying);
        if (mine == _shown)
        {
            Note.RemoveClass("shown");
        }
    }
}
