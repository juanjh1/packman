using System;

namespace Packman.Models;
using Interfaces;
using Enums;
public class Ghost:  IMapElement
{
    private int _x;
    private int _y;
    private CellType _type;

    public int Y
    {
        get => _y;
        set
        {
            _y = value;
        }
    }
    public string image {set; get;} 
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