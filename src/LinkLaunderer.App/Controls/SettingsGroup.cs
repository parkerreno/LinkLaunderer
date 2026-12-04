namespace LinkLaunderer.Controls;

using System.ComponentModel;
using Microsoft.Maui.Controls.Shapes;

/// <summary>
/// Stacks settings cards so only the first and last visible card of the group are
/// rounded, matching the grouped-list style used by Material apps.
/// </summary>
public class SettingsGroup : VerticalStackLayout
{
    private const double GroupCornerRadius = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsGroup"/> class.
    /// </summary>
    public SettingsGroup()
    {
        this.Spacing = 2;
    }

    /// <inheritdoc/>
    protected override void OnChildAdded(Element child)
    {
        base.OnChildAdded(child);

        if (child is VisualElement element)
        {
            element.PropertyChanged += this.OnChildPropertyChanged;
        }

        this.UpdateCornerShapes();
    }

    private void OnChildPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(VisualElement.IsVisible))
        {
            this.UpdateCornerShapes();
        }
    }

    private void UpdateCornerShapes()
    {
        List<Border> borders = this.Children.OfType<Border>().ToList();
        List<Border> visible = borders.Where(border => border.IsVisible).ToList();

        foreach (Border border in borders)
        {
            bool roundTop = visible.Count == 0 || ReferenceEquals(visible[0], border);
            bool roundBottom = visible.Count == 0 || ReferenceEquals(visible[visible.Count - 1], border);
            double topRadius = roundTop ? GroupCornerRadius : 0;
            double bottomRadius = roundBottom ? GroupCornerRadius : 0;

            border.StrokeShape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(topRadius, topRadius, bottomRadius, bottomRadius),
            };
        }
    }
}
