namespace Packman.Models;
using Avalonia;


public class Block
{   
    private int _x {get; set;}
    private int _y {get; set;}
    private int _width {get; set;}
    private int _height {get; set;}
    Block(int x, int y, int width, int height)
    {
        this._x = x;
        this._y = y;
        this._width = width;
        this._height = height;
    }

    public static Block Create(int x, int y, int width, int height)
    {
       return new Block(x, y, width, height);
    }
     
}