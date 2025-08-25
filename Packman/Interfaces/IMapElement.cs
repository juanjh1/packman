using Avalonia.Media;

namespace Packman.Interfaces;

public class IMapElement
{
    public int X { get; set; }
    public int  Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public IImmutableSolidColorBrush Color { get; set; } = Brushes.Blue;
}