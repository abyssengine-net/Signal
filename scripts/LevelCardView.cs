namespace Signal;

/// <summary>
/// A level's card, <c>ui/level-card.ui</c>, the button it is lifting under the pointer by its sheet.
/// A locked one is not chosen: it shakes its head, by the class <c>shake</c> for as long as its
/// animation plays.
/// </summary>
partial class LevelCardView
{
    /// <summary>How long the sheet's <c>shake</c> animation plays.</summary>
    private static readonly TimeSpan Shaking = TimeSpan.FromSeconds(0.45);

    /// <summary>A level that can be played was clicked.</summary>
    public event Action<LevelInfo>? Chosen;

    private LevelInfo _level;

    /// <summary>Shows <paramref name="level"/>: its number and name, its stars, or that it is locked.</summary>
    public void Show(LevelInfo level)
    {
        _level = level;
        Number.Text = level.Number.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        Name.Text = level.Name;
        Card.ToggleClass("locked", level.Locked);
        Star1.ToggleClass("earned", level.Stars >= 1);
        Star2.ToggleClass("earned", level.Stars >= 2);
        Star3.ToggleClass("earned", level.Stars >= 3);
    }

    partial void OnCardClicked()
    {
        if (!_level.Locked)
        {
            Chosen?.Invoke(_level);
        }
        else if (!Card.HasClass("shake"))
        {
            _ = Shake();
        }
    }

    private async Task Shake()
    {
        Card.AddClass("shake");
        await Task.Delay(Shaking);
        Card.RemoveClass("shake");
    }
}
