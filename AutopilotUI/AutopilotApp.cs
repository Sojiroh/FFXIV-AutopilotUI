using Dalamud.Game;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using System.Globalization;

namespace AutopilotUI;

// The one call a plugin makes before it builds its window, and the one it makes when it unloads.
public static class AutopilotApp
{
    internal static AppConfiguration Configuration { get; private set; } = null!;

    // logTag: the short tag of the plugin ("RA"), put in brackets in front of its log and chat lines.
    // gameText: names read from the game that the window shows (duties, items, places), so that the
    // fonts carry their letters in every client language.
    // The plugin's own strings can be used once this returns, so it has to come before anything
    // that builds text: pages, command help.
    public static void Initialize(IDalamudPluginInterface pluginInterface, AppConfiguration configuration, string logTag,
        Func<IEnumerable<string>>? gameText = null)
    {
        if (pluginInterface.Create<Services>() is null)
        {
            throw new InvalidOperationException("Dalamud did not provide the services AutopilotUI needs.");
        }

        Configuration = configuration;
        RunLog.Prefix = $"[{logTag}]";
        if (!Languages.IsKnown(configuration.Language))
        {
            configuration.Language = DetectLanguage();
            configuration.Save();
        }

        var directory = pluginInterface.AssemblyLocation.DirectoryName ?? string.Empty;
        Loc.Initialize(configuration.Language, directory);
        ReportLanguageError();
        Fonts.Initialize(pluginInterface.UiBuilder, directory, gameText);
    }

    public static void SetLanguage(string code)
    {
        Configuration.Language = Languages.Resolve(code).Code;
        Configuration.Save();
        Loc.SetLanguage(code);
        ReportLanguageError();
        Fonts.OnLanguageChanged();
    }

    // Dalamud's own language first, since that is where the player already said what they read;
    // then the game client, then the system.
    private static string DetectLanguage()
    {
        if (Languages.IsKnown(Services.PluginInterface.UiLanguage))
        {
            return Languages.Resolve(Services.PluginInterface.UiLanguage).Code;
        }

        switch (Services.ClientState.ClientLanguage)
        {
            case ClientLanguage.German: return Languages.German.Code;
            case ClientLanguage.French: return Languages.French.Code;
            case ClientLanguage.Japanese: return Languages.Japanese.Code;
        }

        return Languages.Resolve(CultureInfo.InstalledUICulture.TwoLetterISOLanguageName).Code;
    }

    private static void ReportLanguageError()
    {
        if (Loc.LoadError is { } error)
        {
            RunLog.Warning(error);
        }
    }

    public static void Dispose()
    {
        Fonts.Dispose();
        Configuration.Save();
    }
}

internal sealed class Services
{
    [PluginService] public static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] public static ITextureProvider Texture { get; private set; } = null!;
    [PluginService] public static IPluginLog Log { get; private set; } = null!;
    [PluginService] public static IClientState ClientState { get; private set; } = null!;
}
