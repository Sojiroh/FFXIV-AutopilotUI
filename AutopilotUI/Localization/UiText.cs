namespace AutopilotUI;

// The library's own strings. Their keys all start with "ui.", which a plugin's language files can
// use too when one of them has to read differently there.
internal static class UiText
{
    internal static class Common
    {
        public static readonly LocString Start = new("ui.common.start", "Start");
        public static readonly LocString Stop = new("ui.common.stop", "Stop");
        public static readonly LocString StopRun = new("ui.common.stopRun", "Stop the run");
        public static readonly LocString Close = new("ui.common.close", "Close");
        public static readonly LocString Minimize = new("ui.common.minimize", "Minimize");
        public static readonly LocString Restore = new("ui.common.restore", "Restore");
        public static readonly LocString Open = new("ui.common.open", "Open");
        public static readonly LocString Search = new("ui.common.search", "Search");
        public static readonly LocString NoMatches = new("ui.common.noMatches", "Nothing matches \"{0}\"");
        public static readonly LocString DragAdjustHint = new("ui.common.dragAdjustHint", "Drag to adjust, or click the buttons.");
    }

    internal static class Status
    {
        public static readonly LocString Setup = new("ui.status.setup", "Setup");
        public static readonly LocString SetupNeeded = new("ui.status.setupNeeded", "Setup needed");
        public static readonly LocString NotReady = new("ui.status.notReady", "Not ready");
        public static readonly LocString Ready = new("ui.status.ready", "Ready");
        public static readonly LocString ReadyTitle = new("ui.status.readyTitle", "Ready when you are");
        public static readonly LocString Running = new("ui.status.running", "Running");
    }

    internal static class Window
    {
        public static readonly LocString Group = new("ui.window.group", "Window");
        public static readonly LocString Language = new("ui.window.language", "Language");
        public static readonly LocString LanguageDetail = new("ui.window.languageDetail", "Names that come from the game, such as duties and jobs, always follow the game client.");
        public static readonly LocString DragAnywhere = new("ui.window.dragAnywhere", "Drag the window from anywhere");
        public static readonly LocString DragAnywhereDetail = new("ui.window.dragAnywhereDetail", "Off, only the header bar moves it.");
    }

    internal static class Log
    {
        public static readonly LocString Title = new("ui.log.title", "Log");
        public static readonly LocString Subtitle = new("ui.log.subtitle", "What the plugin did, newest at the bottom. Copy it when something goes wrong.");
        public static readonly LocString Copy = new("ui.log.copy", "Copy log");
        public static readonly LocString Clear = new("ui.log.clear", "Clear");
        public static readonly LocString Empty = new("ui.log.empty", "Nothing logged yet.");
    }

    internal static class About
    {
        public static readonly LocString Title = new("ui.about.title", "About");
        public static readonly LocString Version = new("ui.about.version", "Version");
        public static readonly LocString MadeBy = new("ui.about.madeBy", "Made by");
        public static readonly LocString Licence = new("ui.about.licence", "Licence");
        public static readonly LocString Source = new("ui.about.source", "Source");
        public static readonly LocString Commands = new("ui.about.commands", "Commands");
        public static readonly LocString Credits = new("ui.about.credits", "Credits");
        public static readonly LocString CreditIntro = new("ui.about.creditIntro", "The window, its components and its look come from another plugin of this series:");
    }
}
