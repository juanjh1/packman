using Avalonia.Media;

namespace Packman.ViewModels;
using Models;
public class GhostViewModel
{
    private Ghost ghost {get;set;}


    public GhostViewModel(IImmutableSolidColorBrush  color)
    {
        ghost = new Ghost();
        ghost.Color = color;
        
    }

    public void imVunerable()
    {
        ghost.ImVulnerable = !ghost.ImVulnerable;
    }

    public void SetX(int x)
    {
        ghost.X = x;
    }
    
    public void SetY(int y)
    {
        ghost.Y = y;
    }

    public int GetX()
    {
        return ghost.X;
    }

    public int GetY()
    {
        return ghost.Y;
    }

}