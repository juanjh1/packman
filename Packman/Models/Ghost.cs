namespace Packman.Models;
using Interfaces;
public class Ghost:  IMapElement
{
    private bool _vunerableState = false;

    public bool ImVulnerable
    {
        get => _vunerableState;
        set => _vunerableState= value;
    }
    
    public string Name { get; set; }
}