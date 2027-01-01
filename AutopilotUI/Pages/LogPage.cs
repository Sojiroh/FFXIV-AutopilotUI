using AutopilotUI.Components;
using AutopilotUI.Shell;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin;
using System.Numerics;
using System.Text;

namespace AutopilotUI.Pages;

// Everything written to RunLog, with a button that copies it for a bug report.
public static class LogPage
{
    private const string TimeFormat = "HH:mm:ss";
    private const float TimeColumn = 74f;

    // context: what else a report should say about the moment it was copied (job, mode), or null.
    public static AppPage Create(Func<string?>? context = null)
    {
        var view = new View(context);
        return new AppPage(UiText.Log.Title, FontAwesomeIcon.Terminal, view.Draw) { Badge = static () => Badge() };
    }

    private static Vector4? Badge() => RunLog.Unseen switch
    {
        null => null,
        LogLevel.Error => Styling.AccentRose,
        _ => Styling.AccentAmber,
    };

    private sealed class View(Func<string?>? context)
    {
        private LogLine[] lines = [];
        private int version = -1;

        public void Draw()
        {
            PageHeader.Draw(Loc.T(UiText.Log.Title), Loc.T(UiText.Log.Subtitle));
            RunLog.MarkSeen();
            if (version != RunLog.Version)
            {
                version = RunLog.Version;
                lines = RunLog.Snapshot();
            }

            if (PillButton.Draw("##ap_log_copy", Loc.T(UiText.Log.Copy), Styling.AccentArc, PillButton.Emphasis.Tinted, FontAwesomeIcon.Copy, lines.Length > 0))
            {
                ImGui.SetClipboardText(Text());
            }

            ImGui.SameLine();
            if (PillButton.Draw("##ap_log_clear", Loc.T(UiText.Log.Clear), Styling.AccentRose, PillButton.Emphasis.Ghost, FontAwesomeIcon.Trash, lines.Length > 0))
            {
                RunLog.Clear();
            }

            Styling.VSpace(8f);
            using var list = ImRaii.Child("##ap_log_lines", new Vector2(-1f, -1f), false, ImGuiWindowFlags.None);
            if (!list)
            {
                return;
            }

            if (lines.Length == 0)
            {
                TextDraw.Hint(Loc.T(UiText.Log.Empty));
                return;
            }

            var timeColumn = TimeColumn * ImGuiHelpers.GlobalScale;
            using (Fonts.PushCaption())
            {
                foreach (var line in lines)
                {
                    var left = ImGui.GetCursorPosX();
                    using (ImRaii.PushColor(ImGuiCol.Text, Styling.TextMuted))
                    {
                        ImGui.TextUnformatted(line.At.ToString(TimeFormat));
                    }

                    ImGui.SameLine(left + timeColumn);
                    using (ImRaii.PushColor(ImGuiCol.Text, Color(line.Level)))
                    {
                        ImGui.TextWrapped(line.Text);
                    }
                }
            }

            if (ImGui.GetScrollY() >= ImGui.GetScrollMaxY())
            {
                ImGui.SetScrollHereY(1f);
            }
        }

        // Starts with what a bug report needs to be placed: versions, zone, language, and the plugin's
        // own context. English like the lines under it, whatever language the window is in.
        private string Text()
        {
            var manifest = Services.PluginInterface.Manifest;
            var text = new StringBuilder();
            text.Append(manifest.Name).Append(' ').Append(manifest.AssemblyVersion)
                .Append(" · Dalamud ").Append(typeof(IDalamudPluginInterface).Assembly.GetName().Version)
                .Append(" · zone ").Append(Services.ClientState.TerritoryType)
                .Append(" · UI ").Append(Loc.Current.Code);
            if (context?.Invoke() is { Length: > 0 } extra)
            {
                text.Append(" · ").Append(extra);
            }

            text.AppendLine();
            foreach (var line in lines)
            {
                text.Append(line.At.ToString(TimeFormat)).Append(' ').Append(line.Level).Append(' ').AppendLine(line.Text);
            }

            return text.ToString();
        }
    }

    private static Vector4 Color(LogLevel level) => level switch
    {
        LogLevel.Error => Styling.AccentRoseSoft,
        LogLevel.Warning => Styling.AccentAmberSoft,
        LogLevel.Debug => Styling.TextDim,
        _ => Styling.TextSecondary,
    };
}
