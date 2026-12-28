# FixCore Spike: Tutorial-Maske

Spike-Repo für die Einstiegs-Tour, die beim ersten Start von FixCore läuft. Vollständiger Plan steht in `konzepte/tutorial-maske.md` im Haupt-Repo `FixCore.org`.

## Idee in einem Satz

Wer FixCore das erste Mal öffnet, wird in weniger als drei Minuten durch alle Menüpunkte geführt, versteht wo was liegt und kann die Tour jederzeit mit X wegklicken.

## Wann erscheint die Maske

- **Automatisch**: einmal, beim allerersten Start nach der Installation.
  Flag in `fixcore.settings.json`: `"tutorialSeenVersion": "0.12.17"`.
- **Nach größeren Updates**: wenn eine neue Hauptfunktion dazukam (z. B. RiskGo), öffnet sich die Maske erneut, aber nur für die neuen Punkte („Neu seit deinem letzten Besuch").
- **Manuell**: Sidebar → SUPPORT → **„Tour nochmal starten"**.
- **Nie** gegen den Willen des Nutzers: einmal mit X weggeklickt = für diese Version weg.

## Was in diesem Spike liegt

Nur das **Grundgerüst** mit drei Beispiel-Schritten zum Durchklicken:

- `TutorialOverlay.xaml` / `.cs` — halbtransparenter Overlay-Hintergrund, ein Highlight-Rahmen über einem Element, Erklär-Kasten rechts daneben.
- `TutorialController.cs` — kümmert sich um Flag im Settings-Store, die Reihenfolge, das X.
- `TutorialSteps.cs` — statische Liste der Schritte (hier nur 3: Dashboard, System, RiskGo).

Die vollen 15 Stationen werden Tag 3 (30.12.2026) ergänzt.

## Projektstruktur

```
src/
  FixCore.TutorialOverlay/
    FixCore.TutorialOverlay.csproj     WPF Class Library (net8.0-windows)
    TutorialOverlay.xaml               UserControl
    TutorialOverlay.xaml.cs            Code-behind, Highlight + Erklär-Kasten
    TutorialController.cs              Flag lesen/setzen, Reihenfolge, X-Handling
    TutorialSteps.cs                   Beispiel-Schritte
    SettingsStore.cs                   kleines Interface fuer das Flag
    Demo/
      DemoWindow.xaml                  Fenster mit drei Fake-Icons zum Highlighten
```

## So wird es ins Haupt-Repo übernommen

Nicht als NuGet-Referenz — die Dateien werden als Quellcode in `src/FixCore.App/` von `FixCore-Development` eingepflegt und mit dem echten `SettingsStore` verdrahtet (aktuell: `FixCoreSettings`).

## Grafik-Linie

- Keine Illustrationen, kein Maskottchen. Hübsch heißt ruhig: viel Luft, Icon + ein Satz.
- Highlight-Ring in `FixCore.AccentBrush` (DynamicResource).
- Erklär-Kasten im gleichen Card-Stil wie das Dashboard (`Card`-Style).
- Alle Textfarben über `TextPrimary` / `TextSecondary`.

## Status

- [x] Tag 2 (28.12.2026): Grundgerüst + Haupt-Repo-Integration
- [ ] Tag 3 (29.12.2026 bzw. 30.12.2026): alle 15 Schritte + „Tour nochmal starten"-Button
- [ ] Review durch Marco

## Lizenz

Siehe Haupt-Repo. Dieser Spike ist nicht für den Produktivbetrieb.
