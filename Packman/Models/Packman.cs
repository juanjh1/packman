using System.Collections.Generic;
using Avalonia.Media;

namespace Packman.Models;
using Interfaces;
public class Packman : IMapElement
{
    public int Points { get; set; }
    public int Lives {get ; set; }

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

       
    public IImmutableSolidColorBrush Color { get; set; } = Brushes.Yellow;
    
    private string BasicMove(int[,] map, Dictionary<int, string> actions, int XOffset, int YOffset , bool vulnerable)
    {
        string final = "";
        int XFinal = this._x + XOffset; 
        int YFinal = this._y + YOffset;
        
        int option = map[YFinal ,  XFinal];
        
        if (actions.ContainsKey(option) && actions[option] == "N"){ return "N"; }

        if (actions.ContainsKey(option) && actions[option] == "S")
        {
            this.Points += 20;
        }
        
        if (actions.ContainsKey(option) && actions[option] == "P")
        {
            this.Points += 50;
            final += "P";
        }

        if (actions.ContainsKey(option) && actions[option] == "G")
        {
            if (!vulnerable)
            {  
                Lives -= 1;
                
            }

            if (Lives <= 0)
            {
                return "O";
            }
        }
        
        this._x = XFinal;
        this._y = YFinal;
        return final;
        
    }
    
    public string Up(int[,] map, Dictionary<int, string> actions, bool ghostIsVunerable) => BasicMove(map, actions, 0, -1, ghostIsVunerable);
    public string Down(int[,] map, Dictionary<int, string> actions, bool ghostIsVunerable) => BasicMove(map, actions, 0, 1, ghostIsVunerable);
    public string Left(int[,] map, Dictionary<int, string> actions, bool ghostIsVunerable) => BasicMove(map, actions, -1, 0, ghostIsVunerable);
    public string Right(int[,] map, Dictionary<int, string> actions, bool ghostIsVunerable) => BasicMove(map, actions, 1, 0, ghostIsVunerable);
    
}