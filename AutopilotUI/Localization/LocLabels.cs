namespace AutopilotUI;

// The labels of a dropdown, translated once per language instead of once per frame.
public sealed class LocLabels(params LocString[] entries)
{
    private string[]? labels;
    private int version;

    public string[] Current
    {
        get
        {
            if (labels is null || version != Loc.Version)
            {
                version = Loc.Version;
                labels = new string[entries.Length];
                for (var index = 0; index < entries.Length; index++)
                {
                    labels[index] = Loc.T(entries[index]);
                }
            }

            return labels;
        }
    }
}
