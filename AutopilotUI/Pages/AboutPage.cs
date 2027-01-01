using AutopilotUI.Components;
using AutopilotUI.Shell;
using Dalamud.Interface;
using Dalamud.Interface.Utility;

namespace AutopilotUI.Pages;

// What the About page adds to the name, punchline, author, version and source link, all of which it
// reads from the plugin's manifest.
public sealed class AboutInfo
{
    public string Licence { get; init; } = "AGPL-3.0-or-later";

    public (string Command, LocString Does)[] Commands { get; init; } = [];

    // Anything the plugin wants said under the credits, one paragraph each.
    public LocString[] Notes { get; init; } = [];
}

public static class AboutPage
{
    // Attribution required by the NOTICE of the project this interface comes from. It has to be on
    // the About screen of every plugin that uses it; never translated or altered.
    public const string CreditText = "Based on Auto PVP Series Grind by XeldarAlz";
    public const string CreditUrl = "https://github.com/XeldarAlz/FFXIV-AutoPVPSeriesGrind";

    public static AppPage Create(AboutInfo info) => new(UiText.About.Title, FontAwesomeIcon.InfoCircle, () => Draw(info));

    private static void Draw(AboutInfo info)
    {
        var manifest = Services.PluginInterface.Manifest;
        PageHeader.Draw(manifest.Name, manifest.Punchline ?? string.Empty);

        using (SettingsGroup.Begin(Loc.T(UiText.About.Title)))
        {
            Fact(Loc.T(UiText.About.Version), manifest.AssemblyVersion.ToString());
            Fact(Loc.T(UiText.About.MadeBy), manifest.Author);
            Fact(Loc.T(UiText.About.Licence), info.Licence);
            if (manifest.RepoUrl is { Length: > 0 } repoUrl)
            {
                var open = Loc.T(UiText.Common.Open);
                SettingsRow.Draw(Loc.T(UiText.About.Source), repoUrl, PillButton.Width(open, FontAwesomeIcon.ExternalLinkAlt) / ImGuiHelpers.GlobalScale,
                    static () =>
                    {
                        if (PillButton.Draw("##ap_about_source", Loc.T(UiText.Common.Open), Styling.AccentArc, PillButton.Emphasis.Tinted, FontAwesomeIcon.ExternalLinkAlt))
                        {
                            UrlActions.OpenOrCopy(Services.PluginInterface.Manifest.RepoUrl!);
                        }
                    });
            }
        }

        if (info.Commands.Length > 0)
        {
            using (SettingsGroup.Begin(Loc.T(UiText.About.Commands)))
            {
                foreach (var (command, does) in info.Commands)
                {
                    Fact(command, Loc.T(does));
                }
            }
        }

        using (SettingsGroup.Begin(Loc.T(UiText.About.Credits)))
        {
            SettingsRow.Note(Loc.T(UiText.About.CreditIntro), Styling.TextSecondary);
            SettingsRow.Note(CreditText, Styling.TextStrong);
            if (PillButton.Draw("##ap_about_credit", CreditUrl, Styling.AccentArc, PillButton.Emphasis.Ghost, FontAwesomeIcon.ExternalLinkAlt))
            {
                UrlActions.OpenOrCopy(CreditUrl);
            }

            foreach (var note in info.Notes)
            {
                SettingsRow.Note(Loc.T(note));
            }
        }
    }

    private static void Fact(string label, string value) => SettingsControls.DrawValue(label, null, value, Styling.TextStrong);
}
