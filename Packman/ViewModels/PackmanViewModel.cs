using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Controls.Chrome;
using Avalonia.Styling;

namespace Packman.ViewModels;
using Models;
public class PackmanViewModel: INotifyPropertyChanged
{
    private Packman _packman;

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
    
    public PackmanViewModel()
    {
        _packman = new Packman()
        {
            Points = 0,
            Lives = 3
        };

        Lives = _packman.Lives;  
        Score = _packman.Points;

    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    

    public int GetX()
    {
        return _packman.X;
    } 
    
    public int GetY()
    {
        return _packman.Y;
    } 
    
    public int GetLives()
    {
        return _packman.Lives;
    }

    public void SetX(int value)
    {
        _packman.X = value;
    }
    
    
    public void SetY(int value)
    {
        _packman.Y = value;
    }
    
    public string Up(int[,] map, Dictionary<int, string> actions  )
    {
        string r = _packman.Up(map, actions);
        SyncWithModel();
        return r;
    }

    public string  Down(int[,] map, Dictionary<int, string> actions )
    {
        string r = _packman.Down(map, actions );
        SyncWithModel();
        return r;
    }

    public string Left(int[,] map,  Dictionary<int, string> actions )
    {
          string r = _packman.Left(map, actions);
          SyncWithModel();
          return r;
    }
    public string Right(int[,] map,  Dictionary<int, string> actions )
    {   
        string r =_packman.Right(map, actions);
        SyncWithModel();
        return r;

    }
    private void SyncWithModel()
    {
        Lives = _packman.Lives;
        Score = _packman.Points;
    }

    
}