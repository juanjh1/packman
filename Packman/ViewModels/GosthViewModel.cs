using Avalonia.Media;

namespace Packman.ViewModels;
using Models;
public class GosthViewModel
{
    private Ghost ghost {get;set;}


    public GosthViewModel(IImmutableSolidColorBrush  color)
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
        ghost.X = y;
    }

}