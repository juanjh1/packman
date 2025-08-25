using Avalonia.Media;

namespace Packman.Models;
using Interfaces;
public class Pacman : IMapElement
{
    public int Points { get; set; }
    public int Lives {get ; set; }
    
    int X { get; set; }
    int Y { get; set; }
    
    public IImmutableSolidColorBrush Color { get; set; } = Brushes.Yellow;

    
}