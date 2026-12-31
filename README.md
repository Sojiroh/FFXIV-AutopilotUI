# AutopilotUI

The window of the Autopilot plugins, as a library: header bar, navigation rail, Start and Stop dock, settings rows, Log and About pages, fonts and styling. A new Dalamud plugin gets the whole look by supplying its pages and a few lines of setup.

Used by [Raid Autopilot](https://github.com/Sojiroh/FFXIV-RaidAutopilot).

## What you get

- **The window** (`AppWindow`): borderless, collapses to its header, remembers its size, `ResetPlacement()` for when it ends up off screen.
- **The rail**: one button per page, with an optional badge dot each.
- **The dock**: Start while idle, Stop and an optional "finish, then stop" button during a run, and a slim version of it on every other page. Left out when the plugin has nothing to run.
- **A status pill** in the header, fed by the same status the dock uses.
- **Log page**: everything written to `RunLog`, with a Copy log button whose text starts with the plugin version, Dalamud version and zone.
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
   </ItemGroup>
   ```

   The fonts ship from the library; nothing to copy.

3. Derive the settings class from `AppConfiguration`. It brings `Save()`, `SaveSoon()` and the window's own switches:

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

   var home = new AppPage("Run", FontAwesomeIcon.Play, DrawRunPage);
   var settings = new AppPage("Settings", FontAwesomeIcon.SlidersH, DrawSettingsPage);
   var log = LogPage.Create();
   var about = AboutPage.Create(new AboutInfo { Commands = [("/xx", "Opens this window")] });

   window = new AppWindow([home, settings, log, about], new MyRunDriver(controller));
   windows.AddWindow(window);
   PluginInterface.UiBuilder.Draw += windows.Draw;
   ```

   and call `AutopilotApp.Dispose()` when the plugin unloads. The first page is the home page: it gets the dock.

5. Tell the shell about the run by implementing `IRunDriver`:

   ```csharp
   internal sealed class MyRunDriver(Controller controller) : IRunDriver
   {
       public bool Running => controller.Running;
       public AppStatus Status => controller.Running
           ? AppStatus.Running(Styling.AccentArc, Styling.AccentArcSoft, "Working", controller.Status)
           : controller.Blocker is { } why ? AppStatus.NotReady(why) : AppStatus.Ready("Endless");
       public string Plan => "Endless";
       public string Progress => $"{controller.Done} done";
       public void Start() => controller.Start();
       public void Stop() => controller.Stop();
   }
   ```

   `Finish` and `ToggleFinish()` are optional and add the second button. A plugin with nothing to start or stop passes no driver.

## Writing a page

A page is a method that draws. Settings pages are groups of rows:

```csharp
PageHeader.Draw("Settings", "How the run is paced.");

using (SettingsGroup.Begin("Pacing"))
{
    SettingsRow.Draw("Keep going", "Queues again after every run.", SettingsControls.ToggleWidth,
        static () => SettingsControls.DrawToggle(static () => Plugin.Cfg.Endless, static value => Plugin.Cfg.Endless = value, "##endless"),
        SettingsRow.ToggleHeight);
}

SettingsControls.DrawWindowGroup();
```

The controls save by themselves. Keep the lambdas `static`: they run every frame.

Write to the log from anywhere with `RunLog.Info`, `RunLog.Warning`, `RunLog.Error` and `RunLog.Debug`; lines also go to the Dalamud log with the plugin's tag in front. A warning or an error puts a dot on the Log button until the page is opened.

If the window shows names read from the game (duties, items, places), hand them to `Initialize` as `gameText` so the fonts carry their letters in every client language.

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
