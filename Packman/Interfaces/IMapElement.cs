using Avalonia.Media;

namespace Packman.Interfaces;

public class IMapElement
{
    private int _x;
    private int _y;

    public int Y
    {
        get => _y;
        set
        {
            _y = value;
        }
    }

    public int X
    {
        get => _x;
        set
        {
            _x =  value;
        }
    }
    
    public double Width { get; set; }
    
    public double Height { get; set; }
    
    public IImmutableSolidColorBrush Color { get; set; } = Brushes.Blue;
}