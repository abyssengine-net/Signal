namespace Signal;

/// <summary>
/// A panel that opens over the title screen — Settings, Level Select, the quit dialog — by the class
/// <c>open</c> on its overlay. How it comes and goes is its style sheet's; the code says only when.
/// </summary>
internal interface IPanel
{
    /// <summary>Asked to close: its Back, Done or Stay button.</summary>
    event Action? Dismissed;

    /// <summary>Opens it, and gives its first control focus for keys and a gamepad.</summary>
    void Open();

    /// <summary>Closes it.</summary>
    void Close();
}
