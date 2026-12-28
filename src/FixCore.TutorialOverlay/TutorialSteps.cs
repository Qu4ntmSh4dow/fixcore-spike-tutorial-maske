namespace FixCore.TutorialOverlay;

public sealed record TutorialStep(
    string TargetName,      // der Name des XAML-Elements, das gehighlightet wird
    string IconGlyph,       // Segoe MDL2 Assets
    string Title,           // Ueberschrift, meist der Sidebar-Name
    string WhatItDoes,      // 1 Satz, Alltagssprache
    string WhatItIsFor      // 1 Satz, wofuer
);

public static class DefaultTutorialSteps
{
    /// <summary>
    /// Beispiel-Schritte fuer den Spike (3 Stueck). Die vollen 15 Schritte
    /// werden erst im Haupt-Repo an Tag 3 der Roadmap ergaenzt.
    /// </summary>
    public static readonly IReadOnlyList<TutorialStep> Sample = new List<TutorialStep>
    {
        new("DashboardNav",
            "\uE80F",
            "Dashboard",
            "Zeigt dir auf einen Blick, wie es deinem PC heute geht.",
            "Startpunkt. Hier siehst du, ob alles ruhig ist."),

        new("SystemNav",
            "\uE9D9",
            "System",
            "Zeigt was im Rechner steckt und wie er gerade arbeitet.",
            "Wenn du wissen willst, welcher Rechner und welche Teile drin sind."),

        new("RiskGoNav",
            "\uE945",
            "RiskGo",
            "Der stille Waechter: erkennt Krypto-Miner, Ransomware und versteckte Uebertragungen.",
            "Laeuft im Hintergrund, meldet sich nur wenn was ist.")
    };
}
