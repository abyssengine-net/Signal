namespace Signal;

/// <summary>A level of the game, as its card shows it.</summary>
/// <param name="Number">Its number, from 1.</param>
/// <param name="Name">What it is called.</param>
/// <param name="Stars">The stars earned in it, from none to three.</param>
/// <param name="Locked">Whether it cannot be played yet.</param>
internal readonly record struct LevelInfo(int Number, string Name, int Stars, bool Locked);

/// <summary>
/// Level Select, <c>ui/level-select.ui</c>: a card for each level, each a <see cref="LevelCardView"/>
/// added to the grid as the panel is made. Its sheet deals them in one after another as it opens.
/// </summary>
partial class LevelSelectView : IPanel
{
    /// <summary>The game's levels.</summary>
    internal static readonly LevelInfo[] Levels =
    {
        new(1, "OUTPOST", 3, false),
        new(2, "RELAY STATION", 3, false),
        new(3, "DUST LINE", 2, false),
        new(4, "NIGHT CONVOY", 1, false),
        new(5, "STATIC FIELD", 0, false),
        new(6, "BLACK TOWER", 0, true),
        new(7, "DEEP SIGNAL", 0, true),
        new(8, "LAST LIGHT", 0, true),
    };

    /// <inheritdoc/>
    public event Action? Dismissed;

    /// <summary>A level that can be played was picked.</summary>
    public event Action<LevelInfo>? Chosen;

    private LevelCardView? _first;

    partial void OnShown()
    {
        foreach (LevelInfo level in Levels)
        {
            LevelCardView card = Grid.Add<LevelCardView>();
            card.Show(level);
            card.Chosen += picked => Chosen?.Invoke(picked);
            _first ??= card;
        }
    }

    /// <inheritdoc/>
    public void Open()
    {
        Overlay.AddClass("open");
        _first?.Card.Focus();
    }

    /// <inheritdoc/>
    public void Close() => Overlay.RemoveClass("open");

    partial void OnBackClicked() => Dismissed?.Invoke();
}
