using System.Windows;

namespace FixCore.TutorialOverlay.Demo;

public partial class DemoWindow : Window
{
    public DemoWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var store = new InMemorySettingsStore();
        var controller = new TutorialController(
            store,
            DefaultTutorialSteps.Sample,
            currentVersion: "0.12.17");

        if (!controller.ShouldShow()) return;

        Overlay.Visibility = Visibility.Visible;
        Overlay.Start(controller, RootLayer);
        Overlay.Finished += (_, _) => Overlay.Visibility = Visibility.Collapsed;
    }
}
