using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FixCore.TutorialOverlay;

public partial class TutorialOverlay : UserControl
{
    private TutorialController? _controller;
    private FrameworkElement? _host;

    public event EventHandler? Finished;

    public TutorialOverlay()
    {
        InitializeComponent();
    }

    /// <summary>Overlay an das uebergeordnete Fenster binden.</summary>
    public void Start(TutorialController controller, FrameworkElement host)
    {
        _controller = controller;
        _host = host;
        RenderCurrentStep();
    }

    private void RenderCurrentStep()
    {
        if (_controller is null || _host is null) return;
        var step = _controller.Current;

        CardIcon.Text = step.IconGlyph;
        CardTitle.Text = step.Title;
        CardWhatItDoes.Text = step.WhatItDoes;
        CardWhatItIsFor.Text = step.WhatItIsFor;
        CardProgress.Text = $"{_controller.CurrentIndex + 1} von {_controller.TotalSteps}";

        BackButton.IsEnabled = !_controller.IsFirstStep;
        NextButton.Content = _controller.IsLastStep ? "Los geht's" : "Weiter";

        PositionHighlight(step.TargetName);
    }

    private void PositionHighlight(string targetName)
    {
        if (_host is null) return;

        // Ziel im Host-Tree suchen.
        var target = FindDescendant(_host, targetName);
        if (target is null)
        {
            HighlightBorder.Visibility = Visibility.Collapsed;
            // Erklaer-Kasten mittig platzieren.
            ExplainCard.HorizontalAlignment = HorizontalAlignment.Center;
            ExplainCard.VerticalAlignment = VerticalAlignment.Center;
            ExplainCard.Margin = new Thickness(0);
            return;
        }

        var topLeft = target.TranslatePoint(new Point(0, 0), this);
        HighlightBorder.Visibility = Visibility.Visible;
        HighlightBorder.Margin = new Thickness(topLeft.X - 6, topLeft.Y - 6, 0, 0);
        HighlightBorder.Width = target.ActualWidth + 12;
        HighlightBorder.Height = target.ActualHeight + 12;

        // Erklaer-Kasten neben dem Ziel (rechts daneben).
        ExplainCard.HorizontalAlignment = HorizontalAlignment.Left;
        ExplainCard.VerticalAlignment = VerticalAlignment.Top;
        ExplainCard.Margin = new Thickness(
            topLeft.X + target.ActualWidth + 24,
            Math.Max(topLeft.Y - 10, 20),
            0, 0);
    }

    private static FrameworkElement? FindDescendant(DependencyObject root, string name)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is FrameworkElement fe && fe.Name == name)
                return fe;
            var deeper = FindDescendant(child, name);
            if (deeper is not null) return deeper;
        }
        return null;
    }

    private void OnBack(object sender, RoutedEventArgs e)
    {
        _controller?.Previous();
        RenderCurrentStep();
    }

    private void OnNext(object sender, RoutedEventArgs e)
    {
        if (_controller is null) return;
        if (_controller.IsLastStep)
        {
            _controller.Finish();
            Finished?.Invoke(this, EventArgs.Empty);
            return;
        }
        _controller.Next();
        RenderCurrentStep();
    }

    private void OnClose(object sender, RoutedEventArgs e)
    {
        _controller?.Dismiss();
        Finished?.Invoke(this, EventArgs.Empty);
    }
}
