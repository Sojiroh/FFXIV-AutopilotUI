using AutopilotUI.Components;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using System.Numerics;

namespace AutopilotUI.Shell;

internal static class NavRail
{
    private const float TopPad = 12f;
    private const float Gap = 8f;

    public static AppPage? Draw(AppPage[] pages, AppPage current, bool running)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var button = Layout.RailButton * scale;
        var gap = Gap * scale;
        var railOrigin = ImGui.GetCursorScreenPos();
        var avail = ImGui.GetContentRegionAvail().X;
        var x = railOrigin.X + (avail - button) * 0.5f;
        var startY = railOrigin.Y + TopPad * scale;
        var dl = ImGui.GetWindowDrawList();

        var selectedIndex = Math.Max(0, Array.IndexOf(pages, current));
        var indicator = Motion.Approach(Motion.Key("##ap_rail_indicator"), selectedIndex, 16f);
        var indicatorY = startY + (button + gap) * indicator;
        var indicatorMin = new Vector2(x, indicatorY);
        var indicatorMax = indicatorMin + new Vector2(button, button);
        Paint.Glass(dl, indicatorMin, indicatorMax, 12f * scale, Styling.AccentArc, 0.30f);
        Paint.Fill(dl, new Vector2(railOrigin.X, indicatorY + button * 0.25f), new Vector2(railOrigin.X + 3f * scale, indicatorY + button * 0.75f),
            Styling.AccentArc, 2f * scale);

        AppPage? clicked = null;
        for (var index = 0; index < pages.Length; index++)
        {
            var entry = pages[index];
            var y = startY + (button + gap) * index;
            ImGui.SetCursorScreenPos(new Vector2(x, y));
            var hit = Hit.Area(entry.Id, new Vector2(button, button));
            var hover = Motion.Hover(Motion.Key(entry.Id), hit.Hovered);
            var selected = index == selectedIndex;

            if (!selected && hover > 0.01f)
            {
                Paint.Fill(dl, new Vector2(x, y), new Vector2(x + button, y + button), Styling.WithAlpha(Styling.Surface2, 0.8f * hover), 12f * scale);
            }

            var center = new Vector2(x + button * 0.5f, y + button * 0.5f);
            var color = selected ? Styling.TextStrong : Vector4.Lerp(Styling.TextDim, Styling.TextSecondary, hover);
            TextDraw.IconCentered(entry.Icon, center, color);

            // The home page pulses while a run is going, whichever page is open.
            var badge = index == 0 && running
                ? Styling.PulseColor(Styling.AccentBlue, Styling.AccentBlueSoft, Styling.PulseMedium)
                : entry.Badge?.Invoke();
            if (badge is { } badgeColor)
            {
                var badgeCenter = center + new Vector2(button * 0.30f, -button * 0.30f);
                var radius = 3.5f * scale;
                dl.AddCircleFilled(badgeCenter, radius + 1.5f * scale, Paint.Col(Styling.WindowBg));
                dl.AddCircleFilled(badgeCenter, radius, Paint.Col(badgeColor));
            }

            if (hit.Hovered) Tooltip.Show(entry.Label);
            if (hit.Clicked) clicked = entry;
        }

        ImGui.SetCursorScreenPos(railOrigin);
        ImGui.Dummy(new Vector2(avail, TopPad * scale + (button + gap) * pages.Length));
        return clicked;
    }
}
