using System;
using Avalonia.Styling;

namespace Packman.ViewModels;
using Models;
public class PacmanViewModel
{
    private Pacman pacman = new Pacman()
    {
        Height = 10,
        Width = 10,
        X=50,
        Y=50,
        Points = 0,
        Lives = 3
    };

    public double GetX()
    {
        return pacman.X;
    } 
    
    public double GetY()
    {
        return pacman.Y;
    } 
    
    public double GetHeight()
    {
        return pacman.Height;
    } 
    
    public double GetWidth()
    {
        return pacman.Width;
    }

    public int GetPoints()
    {
        return pacman.Points;
    }
    
    
    public int GetLives()
    {
        return pacman.Lives;
    }

    public void SetX(double value)
    {
        pacman.X = value;
    }
    
    
    public void SetY(double value)
    {
        pacman.Y = value;
    }
    
    
    public void Up(int step)
    {
        pacman.Y -= step;
    }

    public void Down(int step)
    {
        pacman.Y += step;
    }

    public void Left(int step)
    {
        pacman.X -= step;
    }
    public void Right(int step)
    {
        pacman.X += step;
    }

   
}