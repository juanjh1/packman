using System;
using System.Collections.Generic;
using Avalonia.Media;

namespace Packman.Models;
using Interfaces;
using Enums;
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
    
    private List<MoveResult> BasicMove(int[,] map, (int x, int y)? initialPosition, int XOffset, int YOffset )
    {
        string final = "";
        int XFinal = this._x + XOffset; 
        int YFinal = this._y + YOffset;
        
        int option = map[YFinal ,  XFinal];
        
        List<MoveResult> results = new List<MoveResult>();
        
        switch (option)
        {
            case (int)CellType.Wall :
                results.Add(MoveResult.Blocked);
                return results;
            case (int)CellType.SmallFruit:
                this.Points += 20;
                results.Add(MoveResult.Moved);
                break;
            case (int)CellType.SuperFruit:
                this.Points += 50;
                results.Add(MoveResult.Moved);
                results.Add(MoveResult.AteSuperFruit);
                break;
            case (int)CellType.Ghost :
                Lives -= 1;
                if (Lives <= 0)
                {   
                    results.Add(MoveResult.Died);
                    return results;
                }

                if (initialPosition != null)
                {
                    this._x = initialPosition.Value.x;
                    this._y = initialPosition.Value.y;
                    Console.WriteLine("cambie la posicion");
                }

                results.Add(MoveResult.Moved);
                return results;
                break;     
        }
        this._x = XFinal;
        this._y = YFinal;
        return  results;
        
    }
    
    public List<MoveResult> Up(int[,] map, (int x, int y)? initialPosition) => BasicMove(map, initialPosition, 0, -1);
    public List<MoveResult> Down(int[,] map, (int x, int y)? initialPosition) => BasicMove(map, initialPosition, 0, 1);
    public List<MoveResult> Left(int[,] map, (int x, int y)? initialPosition) => BasicMove(map, initialPosition, -1, 0);
    public List<MoveResult> Right(int[,] map, (int x, int y)? initialPosition) => BasicMove(map, initialPosition, 1, 0);
    
}