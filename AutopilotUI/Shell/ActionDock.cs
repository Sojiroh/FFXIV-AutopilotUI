using AutopilotUI.Components;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using System.Numerics;

namespace AutopilotUI.Shell;

// The bar under the home page: Start while idle, Stop and the optional finish button during a run.
internal static class ActionDock
{
    private const float PadX = 18f;
    private const float ButtonGap = 12f;

    public static void Draw(IRunDriver run, Vector2 size, float windowRounding)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var origin = ImGui.GetCursorScreenPos();
        var end = origin + size;
        var dl = ImGui.GetWindowDrawList();
        Dock.Background(dl, origin, end, windowRounding);

        var padX = PadX * scale;
        var buttonHeight = Layout.HeroButtonHeight * scale;
        var innerWidth = size.X - padX * 2f;
        ImGui.SetCursorScreenPos(new Vector2(origin.X + padX, origin.Y + (size.Y - buttonHeight) * 0.5f));

        if (run.Running) DrawRunning(run, innerWidth);
        else DrawStart(run, innerWidth);

        ImGui.SetCursorScreenPos(origin);
        ImGui.Dummy(size);
    }

    private static void DrawRunning(IRunDriver run, float innerWidth)
    {
        if (run.Finish is not { } finish)
        {
            if (StopButton.Draw(run.Progress, innerWidth)) run.Stop();
            return;
        }

        var gap = ButtonGap * ImGuiHelpers.GlobalScale;
        var half = (innerWidth - gap) * 0.5f;
        var origin = ImGui.GetCursorScreenPos();
        if (StopButton.Draw(run.Progress, half)) run.Stop();

        ImGui.SetCursorScreenPos(new Vector2(origin.X + half + gap, origin.Y));
        if (HeroButton.Draw(FontAwesomeIcon.FlagCheckered, finish.Title, finish.Detail, finish.Accent, true, null, half))
        {
            run.ToggleFinish();
        }
    }

    private static void DrawStart(IRunDriver run, float innerWidth)
    {
        var status = run.Status;
        var enabled = status.Kind == StatusKind.Ready;
        if (StartButton.Draw(run.Plan, enabled, enabled ? null : status.Detail, innerWidth))
        {
            run.Start();
        }
    }
}
