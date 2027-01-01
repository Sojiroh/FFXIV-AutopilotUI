using Dalamud.Configuration;

namespace AutopilotUI;

// Base of a plugin's saved settings: the window's own switches, and the saving the controls rely on.
[Serializable]
public abstract class AppConfiguration : IPluginConfiguration
{
    private const int SaveDelayMs = 400;

    private long? saveAt;

    public int Version { get; set; }

    // A code from Languages; empty until the first launch has picked one.
    public string Language { get; set; } = string.Empty;

    public bool DragWindowFromAnywhere { get; set; }

    public void Save()
    {
        saveAt = null;
        Services.PluginInterface.SavePluginConfig(this);
    }

    // A dragged slider changes every frame; this writes the file once the dragging has settled.
    public void SaveSoon() => saveAt = Environment.TickCount64 + SaveDelayMs;

    internal void Flush()
    {
        if (saveAt is { } at && Environment.TickCount64 >= at)
        {
            Save();
        }
    }
}
