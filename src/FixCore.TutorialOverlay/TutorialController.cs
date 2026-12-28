namespace FixCore.TutorialOverlay;

/// <summary>
/// Entscheidet, ob die Tour laufen soll, und fuehrt sie Schritt fuer Schritt vor.
/// Unabhaengig von WPF, damit sie testbar bleibt.
/// </summary>
public sealed class TutorialController
{
    private readonly ITutorialSettingsStore _store;
    private readonly IReadOnlyList<TutorialStep> _steps;
    private readonly string _currentVersion;
    private int _index;

    public TutorialController(
        ITutorialSettingsStore store,
        IReadOnlyList<TutorialStep> steps,
        string currentVersion)
    {
        _store = store;
        _steps = steps;
        _currentVersion = currentVersion;
    }

    public int CurrentIndex => _index;
    public int TotalSteps => _steps.Count;
    public TutorialStep Current => _steps[_index];
    public bool IsFirstStep => _index == 0;
    public bool IsLastStep => _index == _steps.Count - 1;

    public bool ShouldShow()
    {
        // Noch nie gesehen -> zeigen.
        if (string.IsNullOrEmpty(_store.TutorialSeenVersion))
            return true;

        // Neue App-Version -> zeigen (damit auch neue Punkte erklaert sind).
        return _store.TutorialSeenVersion != _currentVersion;
    }

    public void Next()
    {
        if (!IsLastStep) _index++;
    }

    public void Previous()
    {
        if (!IsFirstStep) _index--;
    }

    public void Finish()
    {
        _store.MarkTutorialSeen(_currentVersion);
    }

    public void Dismiss()
    {
        // X geklickt: genauso wie Fertig behandeln — nicht nerven.
        _store.MarkTutorialSeen(_currentVersion);
    }
}
