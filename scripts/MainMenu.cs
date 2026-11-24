using Abyss.Core;

namespace Signal;

/// <summary>
/// The title screen, <c>ui/main-menu.ui</c>: its menu, and the panels it opens over itself. Each panel
/// is a document of its own, added under the screen as the title is shown, and opened and closed by a
/// class. Escape, or a gamepad's East button, closes the panel that is open, or asks to quit where
/// none is.
/// </summary>
partial class MainMenu
{
    private SettingsPanel _settings = null!;
    private LevelSelect _levels = null!;
    private QuitDialog _quit = null!;
    private LoadingScreen _loading = null!;
    private Toast _toast = null!;

    /// <summary>The panel open over the menu, and the button that opened it, which has focus again as it closes.</summary>
    private (IPanel Panel, UiElement From)? _open;

    partial void OnShown()
    {
        // Added in the order they are drawn: what comes later is drawn over what came before.
        _settings = Screen.Add<SettingsPanel>();
        _levels = Screen.Add<LevelSelect>();
        _quit = Screen.Add<QuitDialog>();
        _loading = Screen.Add<LoadingScreen>();
        _toast = Screen.Add<Toast>();

        foreach (IPanel panel in new IPanel[] { _settings, _levels, _quit })
        {
            panel.Dismissed += Close;
        }

        _settings.ReduceMotionChanged += on => Screen.ToggleClass("reduce-motion", on);
        _levels.Chosen += level =>
        {
            Close();
            _ = Load(level);
        };
        _quit.Left += () => World.Application.Quit();
    }

    partial void OnPlayClicked() => _ = Load(LevelSelect.Levels[0]);

    partial void OnLevelsClicked() => Open(_levels, Levels);

    partial void OnSettingsClicked() => Open(_settings, Settings);

    partial void OnQuitClicked() => Open(_quit, Quit);

    partial void OnCancel()
    {
        if (_loading.IsShowing)
        {
            return;
        }

        if (_open is not null)
        {
            Close();
        }
        else
        {
            Open(_quit, Quit);
        }
    }

    /// <summary>Opens <paramref name="panel"/> over the menu, which slides back behind it.</summary>
    private void Open(IPanel panel, UiElement from)
    {
        Close();
        _open = (panel, from);
        Screen.AddClass("covered");
        panel.Open();
    }

    /// <summary>Closes the panel that is open, the menu coming forward again.</summary>
    private void Close()
    {
        if (_open is not (IPanel panel, UiElement from))
        {
            return;
        }

        _open = null;
        panel.Close();
        Screen.RemoveClass("covered");
        from.Focus();
        if (panel == _settings)
        {
            _toast.Show("Settings saved");
        }
    }

    /// <summary>Plays the loading screen for a level, then says it is ready, where a game would start it.</summary>
    private async Task Load(LevelInfo level)
    {
        await _loading.Show(level.Name);
        _toast.Show($"{level.Name} is ready");
    }
}
