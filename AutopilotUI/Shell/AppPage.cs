using Dalamud.Interface;
using System.Numerics;

namespace AutopilotUI.Shell;

// One entry of the navigation rail and what it draws. The first page handed to the window is the
// home page: it gets the Start and Stop dock, and the rail marks it while a run is going.
public sealed class AppPage(LocString label, FontAwesomeIcon icon, Action draw)
{
    public string Label => Loc.T(label);

    public FontAwesomeIcon Icon { get; } = icon;

    public Action Draw { get; } = draw;

    // Colour of the dot on the rail button, or null for none. Asked every frame.
    public Func<Vector4?>? Badge { get; init; }

    internal string Id { get; } = $"##ap_nav_{label.Key}";
}

public enum StatusKind { SetupNeeded, NotReady, Ready, Running }

// What the header pill, the dock and the mini player say about the run.
// Label is the pill ("Ready", "Running"); Title and Detail are the two lines of the longer form.
public readonly record struct AppStatus(StatusKind Kind, Vector4 Accent, Vector4 AccentSoft, string Label, string Title, string Detail)
{
    public static AppStatus SetupNeeded(string detail)
        => new(StatusKind.SetupNeeded, Styling.AccentRose, Styling.AccentRoseSoft, Loc.T(UiText.Status.Setup), Loc.T(UiText.Status.SetupNeeded), detail);

    public static AppStatus NotReady(string detail)
        => new(StatusKind.NotReady, Styling.AccentAmber, Styling.AccentAmberSoft, Loc.T(UiText.Status.NotReady), Loc.T(UiText.Status.NotReady), detail);

    public static AppStatus Ready(string detail)
        => new(StatusKind.Ready, Styling.AccentMint, Styling.AccentMintSoft, Loc.T(UiText.Status.Ready), Loc.T(UiText.Status.ReadyTitle), detail);

    public static AppStatus Running(Vector4 accent, Vector4 accentSoft, string phase, string detail)
        => new(StatusKind.Running, accent, accentSoft, Loc.T(UiText.Status.Running), phase, detail);
}

// The second button next to Stop, for plugins that can end a run gracefully.
public readonly record struct FinishAction(string Title, string Detail, Vector4 Accent);

// What the shell needs from the plugin to show and steer a run.
public interface IRunDriver
{
    bool Running { get; }

    AppStatus Status { get; }

    // What Start would do, in a few words; shown under Start and in the collapsed header.
    string Plan { get; }

    // How the run is going, in a few words; shown under Stop.
    string Progress { get; }

    void Start();

    void Stop();

    FinishAction? Finish => null;

    void ToggleFinish() { }
}
