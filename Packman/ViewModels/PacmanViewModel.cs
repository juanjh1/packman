using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Controls.Chrome;
using Avalonia.Styling;

namespace Packman.ViewModels;
using Models;
public class PacmanViewModel: INotifyPropertyChanged
{
    private Pacman pacman;

    private int _lives;
    private int _score;

    public int Lives
    {
        get => _lives;
        set
        {
            if (_lives != value)
            {
                _lives = value;
                OnPropertyChanged();
            }
        }
    }

    public int Score
    {
        get => _score;
        set
        {
            if (_score != value)
            {
                _score = value;
                OnPropertyChanged();
            }
        }
    }
    
    public PacmanViewModel()
    {
        pacman = new Pacman()
        {
            Points = 0,
            Lives = 3
        };

        Lives = pacman.Lives;  
        Score = pacman.Points;

    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    

    public int GetX()
    {
        return pacman.X;
    } 
    
    public int GetY()
    {
        return pacman.Y;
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
    
    public string BasicMove(int[,] map, Dictionary<int, string> actions, int XOffset, int YOffset )
    {
        string final = "";
        int XFinal = pacman.X + XOffset; 
        int YFinal = pacman.Y + YOffset;
        
        int option = map[YFinal ,  XFinal];
        
        if (actions.ContainsKey(option) && actions[option] == "N"){ return "N"; }

        if (actions.ContainsKey(option) && actions[option] == "S")
        {
            pacman.Points += 20;
            Score = pacman.Points;
        }
        
        if (actions.ContainsKey(option) && actions[option] == "P")
        {
            pacman.Points += 50;
            Score = pacman.Points;
            final += "P";
        }
        
        pacman.Y = YFinal;
        pacman.X = XFinal;
        return final;
        
    }
    
    public string Up(int[,] map, Dictionary<int, string> actions )
    {
       return BasicMove(map, actions, 0, -1);
    }

    public string  Down(int[,] map, Dictionary<int, string> actions)
    {
        return BasicMove(map, actions, 0, 1);
    }

    public string Left(int[,] map,  Dictionary<int, string> actions)
    {
        return BasicMove(map, actions, -1,0);
    }
    public string Right(int[,] map,  Dictionary<int, string> actions)
    {
        return BasicMove(map, actions, 1,0);

    }
    
}