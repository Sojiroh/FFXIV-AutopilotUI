using Dalamud.Interface;

namespace AutopilotUI.Components;

public static class StartButton
{
    public static bool Draw(string sublabel, bool enabled, string? disabledReason = null, float width = 0f)
        => HeroButton.Draw(FontAwesomeIcon.Play, "Start", sublabel, Styling.AccentArc, enabled, disabledReason, width);
}
