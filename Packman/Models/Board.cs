using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Timers;
using Avalonia.Threading;
using Packman.Enums;

namespace Packman.Models;
using ViewModels;
public class Board
{
    private int[,] _board;

    public int[,] board
    {
        set { _board = value; }
        get => _board;
    }
    
    public delegate void  EventDelegate();
    
    private Timer _ghostTimer; 
    
    private Timer timer;
   
    private (int rows, int cols) _size;
    public (int x, int y)? intialPosition { get; set; } = null;

    public (int rows, int cols) Size
    {
        get { return _size; }
        set { _size = value; }
    }
    
    
    Dictionary<int, string> _actions; 
    private void DeleteElement(int x, int y)
    {
        _board[y, x] = 0;
    }

    private void SetPacmanOnMap(int x, int y)
    {
        _board[y, x] = 4;
    }
    
    public delegate List<MoveResult> Move(int[,] map, (int x, int y)? initialPosition );

    public Board(int [,] board)
    {
        _board = board;
        _size = (_board.GetLength(0), board.GetLength(1));
        _actions =  new Dictionary<int, string>();

        
    }
    
    
    public bool MovePackman(Move move, PackmanViewModel packmanViewModel , List<GhostViewModel> ghosts)
    {

        int lastx = packmanViewModel.GetX();
        int lasty = packmanViewModel.GetY();

        if (intialPosition == null)
        {
            intialPosition = (1, 1);
        }
        
        List<MoveResult> descriptor = move( _board, intialPosition );

        Console.WriteLine(descriptor);
        
        Console.WriteLine(descriptor.Count);
        Console.WriteLine(!descriptor.Exists(d => d == MoveResult.Blocked));
        if (!descriptor.Exists(d => d == MoveResult.Blocked))
        {
            DeleteElement(lastx, lasty);
        }
        
        if ( descriptor.Exists(d => d == MoveResult.AteSuperFruit) )
        {
            SetTemporaryStateAsync(ghosts);
        }

        if (descriptor.Exists(d => d == MoveResult.Died))
        {
            return true;
        }

        SetPacmanOnMap(packmanViewModel.GetX(), packmanViewModel.GetY());

        return false;
    }
    
    
    public int  GetType(int x , int y) { return _board[y, x]; }
    
    
    public void LinkGhostsToMap(List<GhostViewModel> gostList)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);

        int ghostIndex = 0;
        List<(int x, int y)> lastesPoints = new List<(int x, int y)>();

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                if (_board[y, x] == 5 && ghostIndex < gostList.Count && !lastesPoints.Contains((x, y)))
                {
  

                    gostList[ghostIndex].SetX(x);
                    gostList[ghostIndex].SetY(y);
                    lastesPoints.Add((x, y));
                                      
                    Console.WriteLine($"Ghost {ghostIndex}: X={gostList[ghostIndex].GetX()}, Y={gostList[ghostIndex].GetY()}");
                    ghostIndex++;
                }

                if (ghostIndex >= gostList.Count)
                {
                    break;
                }
            }

            if (ghostIndex >= gostList.Count)
            {
                break;
            }
        }
    }

    
    public  (int x, int y)  LinkPackmanMap(PackmanViewModel packmanViewModel)
    {
        for (int y = 0; y < this._board.GetLength(0); y++)
        {
            for (int x = 0; x < this._board.GetLength(0); x++)
            {
                if (this._board[y, x] == 4)
                {
                    packmanViewModel.SetX(x);
                    packmanViewModel.SetY(y);
                    return (x, y);
                } 
            }
        }
        return (-1, -1);
    }
    
    private async Task SetTemporaryStateAsync(List<GhostViewModel> gostList)
    {
        foreach (var  gost in gostList)
        {
            gost.imVunerable();
        }
        await Task.Delay(3000);
        
        foreach (var  gost in gostList)
        {
            gost.imVunerable();
        }
    }


    public void StartGhosts(List<GhostViewModel> ghost , EventDelegate eventDelegate)
    {
        _ghostTimer = new Timer(500); 
        _ghostTimer.Elapsed += (sender, e) => MoveAllGhosts(ghost, eventDelegate);
        _ghostTimer.AutoReset = true;
        _ghostTimer.Start();
    }
    
    private void MoveAllGhosts(List<GhostViewModel> ghost, EventDelegate eventDelegate)
    {
        foreach (var gost in ghost)
        {
            Random rnd = new Random();
            
            int x = rnd.Next(-1, 2);
            int y  = rnd.Next(-1, 2);
            int pos = _board[y + gost.GetY(), x + gost.GetX()];
            
            while ( pos == (int) CellType.Wall || pos == (int) CellType.Ghost )
            {
                x = rnd.Next(-1, 2);
                y = rnd.Next(-1, 2);
                pos = _board[y + gost.GetY(), x + gost.GetX()];
            }
            
            //Console.WriteLine(x + " " + y);
            //Console.WriteLine(_board[y, x]);
            board[gost.GetY(), gost.GetX()] = 0;
            board[y + gost.GetY(), x + gost.GetX()] = 5;
            //Console.WriteLine($" Y: { gost.GetY()}, X:{  gost.GetX()}");
            gost.SetX(x + gost.GetX());
            gost.SetY(y + gost.GetY());

            Dispatcher.UIThread.Post(() => eventDelegate());

        }
    }

}