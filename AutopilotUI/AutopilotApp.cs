using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace AutopilotUI;

// The one call a plugin makes before it builds its window, and the one it makes when it unloads.
public static class AutopilotApp
{
    internal static AppConfiguration Configuration { get; private set; } = null!;

    // logTag: the short tag of the plugin ("RA"), put in brackets in front of its log and chat lines.
    // gameText: names read from the game that the window shows (duties, items, places), so that the
    // fonts carry their letters in every client language.
    public static void Initialize(IDalamudPluginInterface pluginInterface, AppConfiguration configuration, string logTag,
        Func<IEnumerable<string>>? gameText = null)
    {
        if (pluginInterface.Create<Services>() is null)
        {
            throw new InvalidOperationException("Dalamud did not provide the services AutopilotUI needs.");
        }

        Configuration = configuration;
        RunLog.Prefix = $"[{logTag}]";
        Fonts.Initialize(pluginInterface.UiBuilder, pluginInterface.AssemblyLocation.DirectoryName ?? string.Empty, gameText);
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
