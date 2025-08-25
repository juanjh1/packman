using System;
using Avalonia.Styling;

namespace Packman.ViewModels;
using Models;
public class PacmanViewModel
{
    private Pacman pacman = new Pacman()
    {
        Points = 0,
        Lives = 3
    };

    public int GetX()
    {
        return pacman.X;
    } 
    
    public int GetY()
    {
        return pacman.Y;
    } 

    public int GetPoints()
    {
        return pacman.Points;
    }
    
    
    public int GetLives()
    {
        return pacman.Lives;
    }

    public void SetX(int value)
    {
        pacman.X = value;
    }
    
    
    public void SetY(int value)
    {
        pacman.Y = value;
    }
    
    
    public void Up()
    {
        pacman.Y -= 1;
    }

    public void Down()
    {
        pacman.Y += 1;
    }

    public void Left()
    {
        pacman.X -= 1;
    }
    public void Right()
    {
        pacman.X += 1;
    }

   
}