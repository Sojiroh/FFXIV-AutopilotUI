using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using System.Numerics;

namespace AutopilotUI.Shell;

// The plugin's main window: header bar, navigation rail, the current page, and the Start and Stop
// dock. It collapses to its header on a double click or the minimize button.
public sealed class AppWindow : Window
{
    private const float PageRevealMs = 260f;
    private const float PageSlide = 12f;
    private const float CollapseMs = 280f;
    private const float GripSize = 12f;
    private const float GripInset = 4f;
    private const float MinimumBodyHeight = 260f;
    private const float PlacementMargin = 40f;
    private const ImGuiWindowFlags BaseFlags =
        ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoCollapse;

    private static readonly Vector2 ExpandedMinimumSize = new(620f, Layout.HeaderHeight + Layout.DockHeight + MinimumBodyHeight);
    private static readonly Vector2 Unbounded = new(float.MaxValue, float.MaxValue);
    private static readonly WindowSizeConstraints CompactConstraints = new()
    {
        MinimumSize = new Vector2(HeaderBar.MinimumWidth, Layout.HeaderHeight),
        MaximumSize = Unbounded,
    };
    private static readonly WindowSizeConstraints ExpandedConstraints = new()
    {
        MinimumSize = ExpandedMinimumSize,
        MaximumSize = Unbounded,
    };

    private readonly AppPage[] pages;
    private readonly IRunDriver? run;
    private readonly Vector2 defaultSize;

    private AppPage page;
    private long pageShownTick = Environment.TickCount64;
    private bool resetScroll;

    private bool compact;
    private float collapse;
    private float collapseFrom;
    private long collapseTick;
    private bool sizeDriven;
    private bool placementReset;
    private bool forceExpandedSize;
    private Vector2 expandedSize;
    private IDisposable? chrome;
    private IDisposable? bodyFont;

    // pages: in rail order; the first one is the home page. run: null for a plugin with nothing to
    // start or stop, which then gets no dock and no status pill.
    public AppWindow(AppPage[] pages, IRunDriver? run = null, Vector2? defaultSize = null)
        : base($"{Services.PluginInterface.Manifest.Name}###{Services.PluginInterface.InternalName}Main", BaseFlags)
    {
        ArgumentOutOfRangeException.ThrowIfZero(pages.Length);
        this.pages = pages;
        this.run = run;
        this.defaultSize = defaultSize ?? new Vector2(1040, 780);
        page = pages[0];
        expandedSize = this.defaultSize;
        Size = this.defaultSize;
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = ExpandedConstraints;
        AllowPinning = false;
        AllowClickthrough = false;
    }

    public AppPage Current => page;

    public AppPage Home => pages[0];

    public bool Compact => compact;

    public void Show(AppPage target)
    {
        if (page != target)
        {
            page = target;
            pageShownTick = Environment.TickCount64;
            resetScroll = true;
        }

        if (compact) ToggleCompact();
        IsOpen = true;
    }

    public void TogglePage(AppPage target)
    {
        if (IsOpen && page == target && !compact) IsOpen = false;
        else Show(target);
    }

    // Back on screen at the default size, for a window that ended up somewhere unreachable.
    public void ResetPlacement()
    {
        placementReset = true;
        Show(page);
    }

    public void ToggleCompact()
    {
        compact = !compact;
        collapseFrom = collapse;
        collapseTick = Environment.TickCount64;
    }

    public override void OnOpen() => pageShownTick = Environment.TickCount64;

    public override void PreDraw()
    {
        bodyFont = Fonts.PushBody();
        chrome = Styling.PushChrome(Vector2.Zero);
        AdvanceCollapse();
        ApplyPlacement();

        var wasSizeDriven = sizeDriven;
        sizeDriven = compact || collapse > 0f;
        Flags = sizeDriven ? BaseFlags | ImGuiWindowFlags.NoResize : BaseFlags;
        SizeConstraints = sizeDriven ? CompactConstraints : ExpandedConstraints;

        if (!AutopilotApp.Configuration.DragWindowFromAnywhere)
        {
            Flags |= ImGuiWindowFlags.NoMove;
        }

        if (sizeDriven)
        {
            var height = expandedSize.Y + (Layout.HeaderHeight - expandedSize.Y) * collapse;
            Size = new Vector2(expandedSize.X, height);
            SizeCondition = ImGuiCond.Always;
            return;
        }

        if (wasSizeDriven || forceExpandedSize)
        {
            forceExpandedSize = false;
            Size = expandedSize;
            SizeCondition = ImGuiCond.Always;
            return;
        }

        SizeCondition = ImGuiCond.FirstUseEver;
    }

    private void ApplyPlacement()
    {
        if (!placementReset)
        {
            Position = null;
            return;
        }

        placementReset = false;
        var viewport = ImGui.GetMainViewport();
        var scale = ImGuiHelpers.GlobalScale;
        var margin = new Vector2(PlacementMargin * scale);
        var room = (viewport.WorkSize - margin * 2f) / scale;
        expandedSize = Vector2.Clamp(defaultSize, ExpandedMinimumSize, Vector2.Max(room, ExpandedMinimumSize));
        forceExpandedSize = true;
        Position = viewport.WorkPos + margin;
        PositionCondition = ImGuiCond.Always;
    }

    private void AdvanceCollapse()
    {
        var target = compact ? 1f : 0f;
        if (Motion.Reduced)
        {
            collapse = target;
            return;
        }

        var span = MathF.Abs(target - collapseFrom);
        if (span <= 0.0001f)
        {
            collapse = target;
            return;
        }

        var elapsed = (Environment.TickCount64 - collapseTick) / (CollapseMs * span);
        var t = Math.Clamp(elapsed, 0f, 1f);
        collapse = collapseFrom + (target - collapseFrom) * Motion.EaseInOutCubic(t);
    }

    public override void PostDraw()
    {
        chrome?.Dispose();
        chrome = null;
        bodyFont?.Dispose();
        bodyFont = null;
        AutopilotApp.Configuration.Flush();
    }

    public override void Draw()
    {
        var scale = ImGuiHelpers.GlobalScale;
        var headerHeight = Layout.HeaderHeight * scale;
        var windowSize = ImGui.GetWindowSize();
        if (HeaderBar.HandleDrag(ImGui.GetWindowPos(), windowSize.X, headerHeight)) ToggleCompact();

        var windowPos = ImGui.GetWindowPos();
        var windowRounding = Styling.WindowRounding * scale;
        var dl = ImGui.GetWindowDrawList();

        if (collapse >= 0.999f)
        {
            HeaderBar.Draw(this, run, windowPos, windowSize.X, headerHeight, windowRounding, compact: true);
            return;
        }

        if (!sizeDriven) expandedSize = windowSize / scale;

        Ambient.Draw(dl, windowPos, windowPos + windowSize);
        HeaderBar.Draw(this, run, windowPos, windowSize.X, headerHeight, windowRounding, compact: false);

        using var bodyAlpha = ImRaii.PushStyle(ImGuiStyleVar.Alpha, MathF.Max(0.001f, 1f - collapse));
        DrawBody(windowPos, windowSize, headerHeight, windowRounding);
        if (!sizeDriven) DrawResizeGrip(dl, windowPos + windowSize);
    }

    private static void DrawResizeGrip(ImDrawListPtr dl, Vector2 corner)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var grip = GripSize * scale;
        var inset = GripInset * scale;
        var anchor = corner - new Vector2(inset, inset);
        var hovered = ImGui.IsMouseHoveringRect(corner - new Vector2(grip + inset, grip + inset), corner);
        var color = Paint.Col(Styling.WithAlpha(Styling.TextStrong, hovered ? 0.38f : 0.14f));
        for (var lineIndex = 1; lineIndex <= 3; lineIndex++)
        {
            var offset = lineIndex * grip / 3f;
            dl.AddLine(anchor - new Vector2(offset, 0f), anchor - new Vector2(0f, offset), color, 1.4f * scale);
        }
    }

    private void DrawBody(Vector2 windowPos, Vector2 windowSize, float headerHeight, float windowRounding)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var dl = ImGui.GetWindowDrawList();
        var home = page == pages[0];
        var dockHeight = run is null ? 0f
            : home ? Layout.DockHeight * scale
            : run.Running ? Layout.MiniPlayerHeight * scale
            : 0f;
        var railWidth = Layout.RailWidth * scale;
        var bodyTop = windowPos.Y + headerHeight;
        var bodyHeight = windowSize.Y - headerHeight - dockHeight;
        if (bodyHeight < 1f) return;

        ImGui.SetCursorScreenPos(new Vector2(windowPos.X, bodyTop));
        using (var rail = ImRaii.Child("##ap_rail", new Vector2(railWidth, bodyHeight), false, ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse))
        {
            if (rail.Success && NavRail.Draw(pages, page, run?.Running == true) is { } target) Show(target);
        }

        Paint.Hairline(dl, new Vector2(windowPos.X + railWidth, bodyTop + 10f * scale), new Vector2(windowPos.X + railWidth, bodyTop + bodyHeight - 10f * scale));

        ImGui.SetCursorScreenPos(new Vector2(windowPos.X + railWidth, bodyTop));
        var padding = Layout.ContentPadding * scale;
        var rightInset = Layout.ContentRightInset * scale;
        using (ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, new Vector2(padding, padding * 0.8f)))
        using (var content = ImRaii.Child("##ap_page", new Vector2(windowSize.X - railWidth - rightInset, bodyHeight), false, ImGuiWindowFlags.AlwaysUseWindowPadding))
        {
            if (content) DrawPage();
        }

        if (run is null || dockHeight <= 0f) return;
        ImGui.SetCursorScreenPos(new Vector2(windowPos.X, windowPos.Y + windowSize.Y - dockHeight));
        var dockSize = new Vector2(windowSize.X, dockHeight);
        if (home) ActionDock.Draw(run, dockSize, windowRounding);
        else if (MiniPlayer.Draw(run, dockSize, windowRounding)) Show(pages[0]);
    }

    private void DrawPage()
    {
        if (resetScroll)
        {
            ImGui.SetScrollY(0f);
            resetScroll = false;
        }

        using var reveal = Motion.PushReveal(Motion.Reveal(pageShownTick, PageRevealMs), PageSlide);
        page.Draw();
    }
}
