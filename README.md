# AutopilotUI

The window of the Autopilot plugins, as a library: header bar, navigation rail, Start and Stop dock, settings rows, Log and About pages, fonts and styling. A new Dalamud plugin gets the whole look by supplying its pages and a few lines of setup.

Used by [Raid Autopilot](https://github.com/Sojiroh/FFXIV-RaidAutopilot).

## What you get

- **The window** (`AppWindow`): borderless, collapses to its header, remembers its size, `ResetPlacement()` for when it ends up off screen.
- **The rail**: one button per page, with an optional badge dot each.
- **The dock**: Start while idle, Stop and an optional "finish, then stop" button during a run, and a slim version of it on every other page. Left out when the plugin has nothing to run.
- **A status pill** in the header, fed by the same status the dock uses.
- **Nine languages**: English, Deutsch, Français, Español, Português (Brasil), Русский, Türkçe, 日本語 and 中文. The library's own text is translated already, the language is picked on first launch and changed from a row in the Window settings group, and the fonts follow it.
- **Log page**: everything written to `RunLog`, with a Copy log button whose text starts with the plugin version, Dalamud version, zone and language.
- **About page**: name, punchline, author, version and source link read from the plugin's manifest, your command list, and the required credit.
- **Components** for your own pages: `SettingsGroup`, `SettingsRow`, `SettingsControls` (toggle, slider, dropdown, text, range), `PageHeader`, `PillButton`, `HeroButton`, `IconButton`, `StatTile`, `ProgressRing`, `Stepper`, `Dropdown`, `ToggleSwitch`, `Tooltip`.
- **Drawing helpers**: `Styling` (colours, spacing), `Paint`, `TextDraw`, `Motion`, `Fonts`.

## Adding it to a plugin

1. Add the library next to the plugin project:

   ```
   git submodule add https://github.com/Sojiroh/FFXIV-AutopilotUI AutopilotUI
   ```

2. Reference it from the plugin's `.csproj`, and put the plugin icon at `Images/Icon.png`:

   ```xml
   <ItemGroup>
     <ProjectReference Include="..\AutopilotUI\AutopilotUI\AutopilotUI.csproj">
       <Private>true</Private>
     </ProjectReference>
     <Using Include="AutopilotUI" />
     <Content Include="Images\Icon.png" CopyToOutputDirectory="PreserveNewest" />
     <Content Include="Localization\*.json" CopyToOutputDirectory="PreserveNewest" />
   </ItemGroup>
   ```

   The fonts and the library's own language files ship from the library; nothing to copy.

3. Derive the settings class from `AppConfiguration`. It brings `Save()`, `SaveSoon()`, the chosen language and the window's own switches:

   ```csharp
   [Serializable]
   public sealed class Configuration : AppConfiguration
   {
       public bool Endless { get; set; }
   }
   ```

4. Build the window in the plugin's constructor:

   ```csharp
   Cfg = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
   AutopilotApp.Initialize(PluginInterface, Cfg, logTag: "XX");

   var home = new AppPage(L.Nav.Run, FontAwesomeIcon.Play, DrawRunPage);
   var settings = new AppPage(L.Nav.Settings, FontAwesomeIcon.SlidersH, DrawSettingsPage);
   var log = LogPage.Create();
   var about = AboutPage.Create(new AboutInfo { Commands = [("/xx", L.Command.Open)] });

   window = new AppWindow([home, settings, log, about], new MyRunDriver(controller));
   windows.AddWindow(window);
   PluginInterface.UiBuilder.Draw += windows.Draw;
   ```

   and call `AutopilotApp.Dispose()` when the plugin unloads. The first page is the home page: it gets the dock. `L` is the plugin's table of strings, described under [Languages](#languages); `Initialize` has to run before anything reads one.

5. Tell the shell about the run by implementing `IRunDriver`:

   ```csharp
   internal sealed class MyRunDriver(Controller controller) : IRunDriver
   {
       public bool Running => controller.Running;
       public AppStatus Status => controller.Running
           ? AppStatus.Running(Styling.AccentArc, Styling.AccentArcSoft, Loc.T(L.Run.Working), controller.Status)
           : controller.Blocker is { } why ? AppStatus.NotReady(why.Shown) : AppStatus.Ready(Loc.T(L.Run.Endless));
       public string Plan => Loc.T(L.Run.Endless);
       public string Progress => Loc.T(L.Run.Done, controller.Done);
       public void Start() => controller.Start();
       public void Stop() => controller.Stop();
   }
   ```

   `Finish` and `ToggleFinish()` are optional and add the second button. A plugin with nothing to start or stop passes no driver.

## Writing a page

A page is a method that draws. Settings pages are groups of rows:

```csharp
PageHeader.Draw(Loc.T(L.Nav.Settings), Loc.T(L.Settings.Subtitle));

using (SettingsGroup.Begin(Loc.T(L.Settings.Pacing)))
{
    SettingsRow.Draw(Loc.T(L.Settings.KeepGoing), Loc.T(L.Settings.KeepGoingDetail), SettingsControls.ToggleWidth,
        static () => SettingsControls.DrawToggle(static () => Plugin.Cfg.Endless, static value => Plugin.Cfg.Endless = value, "##endless"),
        SettingsRow.ToggleHeight);
}

SettingsControls.DrawWindowGroup();
```

The controls save by themselves. Keep the lambdas `static`: they run every frame. `DrawWindowGroup` is where the language picker lives.

Write to the log from anywhere with `RunLog.Info`, `RunLog.Warning`, `RunLog.Error` and `RunLog.Debug`; lines also go to the Dalamud log with the plugin's tag in front. A warning or an error puts a dot on the Log button until the page is opened.

If the window shows names read from the game (duties, items, places), hand them to `Initialize` as `gameText` so the fonts carry their letters in every client language.

## Languages

Every string the player reads is a `LocString`: a key and the English text. Keep them in one class of nested groups:

```csharp
internal static class L
{
    internal static class Run
    {
        public static readonly LocString Working = new("run.working", "Working");
        public static readonly LocString Done = new("run.done", "{0} done");
        public static readonly LocPlural Matches = new("run.matches", "{0} match", "{0} matches");
    }
}
```

and read them where they are drawn:

```csharp
Loc.T(L.Run.Working)
Loc.T(L.Run.Done, controller.Done)
Loc.Plural(L.Run.Matches, count)
```

The translations go in `Localization/<code>.json` in the plugin project, one file per language (`en`, `de`, `es`, `fr`, `ja`, `pt`, `ru`, `tr`, `zh`), with the dots of a key as nesting: `"run": { "working": "Arbeitet" }`. A plural has `one` and `other` under its key. English is read from the code, and a string a file lacks falls back to it. Keys starting with `ui.` are the library's own; a plugin's file may repeat one to reword it.

What goes with it:

- `LocLabels` holds the labels of a dropdown and retranslates them when the language changes. Text you build once and keep should compare `Loc.Version` the same way.
- `LocText` pairs a string with a value: `.Shown` for the window, `.English` for the log. Log lines stay English so a copied log reads the same for everyone.
- `Loc.Changed` is raised after a switch, for text held outside the window such as command help.
- `Loc.Upper` and `Loc.Culture` follow the language's own rules for capitals and numbers.
- `LocCheck.Problems(typeof(L), folder, code)` lists what is wrong with one language file: missing, empty, stale or duplicate keys and placeholders that do not match. Link `AutopilotUI/Localization/*.cs` and the plugin's `L.cs` into the test project and assert the list is empty for every code in `Languages.All`; do the same for `typeof(UiText)` against the library's `Localization` folder.

## What the manifest has to hold

The window title, About page and log header come from the plugin's manifest (`YourPlugin.json`): `Name`, `Punchline`, `Author` and `RepoUrl`.

## Licence and credit

AGPL-3.0-or-later; see [LICENSE.md](LICENSE.md) and [NOTICE](NOTICE). A plugin that uses this library is bound by the AGPL too.

The interface comes from another plugin, and its terms require this credit on the About screen and in the README of every plugin that uses it:

```text
Based on Auto PVP Series Grind by XeldarAlz
https://github.com/XeldarAlz/FFXIV-AutoPVPSeriesGrind
```

The About page shows it for you. The README is yours to write.
