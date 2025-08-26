namespace Packman.Models;
using Interfaces;
public class Ghost:  IMapElement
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

    private bool _vunerableState = false;

    public bool ImVulnerable
    {
        get => _vunerableState;
        set => _vunerableState= value;
    }
    
    public string Name { get; set; }
}