using Avalonia.Media;

namespace Packman.Interfaces;

public class IMapElement
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public IImmutableSolidColorBrush Color { get; set; } = Brushes.Blue;
}