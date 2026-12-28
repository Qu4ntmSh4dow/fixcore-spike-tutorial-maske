namespace FixCore.TutorialOverlay;

/// <summary>
/// Kleines Interface, damit der Spike nicht am echten Settings-Store haengt.
/// Im Haupt-Repo wird das durch FixCoreSettings implementiert.
/// </summary>
public interface ITutorialSettingsStore
{
    string? TutorialSeenVersion { get; }
    void MarkTutorialSeen(string currentAppVersion);
}

/// <summary>Einfache In-Memory-Variante fuer die Demo.</summary>
public sealed class InMemorySettingsStore : ITutorialSettingsStore
{
    public string? TutorialSeenVersion { get; private set; }

    public void MarkTutorialSeen(string currentAppVersion)
        => TutorialSeenVersion = currentAppVersion;
}
