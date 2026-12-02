namespace Signal;

/// <summary>
/// The loading screen, <c>ui/loading-screen.ui</c>: shown over everything while a level loads. Its
/// sheet fades it in, turns the spinner and fills the bar; here it stands for a load that takes as long
/// as the bar takes to fill, and a moment more.
/// </summary>
partial class LoadingScreenView
{
    /// <summary>How long a level stands loading: the sheet's bar fills in 2.2 seconds.</summary>
    private static readonly TimeSpan Loading = TimeSpan.FromSeconds(2.6);

    /// <summary>Whether it is shown.</summary>
    public bool IsShowing => Overlay.HasClass("open");

    /// <summary>Shows it for the level called <paramref name="level"/>, until the level has loaded.</summary>
    public async Task Show(string level)
    {
        LevelName.Text = level;
        Overlay.AddClass("open");
        await Task.Delay(Loading);
        Overlay.RemoveClass("open");
    }
}
