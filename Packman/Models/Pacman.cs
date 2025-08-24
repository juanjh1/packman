using Avalonia.Media;

namespace Packman.Models;
using Interfaces;
public class Pacman : IMapElement
{
    public int Points { get; set; }
    public int Lives {get ; set; }
    public IImmutableSolidColorBrush Color { get; set; } = Brushes.Yellow;

    public void Up(int step)
    {
        Y += step;
    }

    public void Down(int step)
    {
        Y -= step;
    }

    public void Left(int step)
    {
        X -= step;
    }
    public void Right(int step)
    {
        X += step;
    }
}