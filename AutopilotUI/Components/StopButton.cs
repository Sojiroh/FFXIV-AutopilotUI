using Dalamud.Interface;

namespace AutopilotUI.Components;

public static class StopButton
{
    public static bool Draw(string? sublabel, float width = 0f)
        => HeroButton.Draw(FontAwesomeIcon.Stop, Loc.T(UiText.Common.Stop), sublabel, Styling.AccentRose, true, null, width);
}
