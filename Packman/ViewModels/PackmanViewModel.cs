using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Packman.Enums;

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
    
    public List<MoveResult> Up(int[,] map, (int x, int y)? initialPosition  )
    {
        List<MoveResult> m = _packman.Up(map, initialPosition);
        SyncWithModel();
        return m;
    }

    public List<MoveResult>  Down(int[,] map,(int x, int y)? initialPosition )
    {
        List<MoveResult> m = _packman.Down(map, initialPosition );
        SyncWithModel();
        return m;
    }

    public List<MoveResult> Left(int[,] map,  (int x, int y)? initialPosition)
    {
          List<MoveResult> m = _packman.Left(map, initialPosition);
          SyncWithModel();
          return m;
    }
    public List<MoveResult> Right(int[,] map,  (int x, int y)? initialPosition )
    {   
        List<MoveResult> m =_packman.Right(map, initialPosition);
        SyncWithModel();
        return m;

    }
    private void SyncWithModel()
    {
        Lives = _packman.Lives;
        Score = _packman.Points;
    }

    
}