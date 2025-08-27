using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Timers;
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
    
    
    public bool MovePackman(Move move, PackmanViewModel packmanViewModel , List<GosthViewModel> ghosts)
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
    
    
    public void LinkGhostsToMap(List<GosthViewModel>gostList)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);

        int ghostIndex = 0;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                if (board[y, x] == 5) 
                {
                    if (ghostIndex < gostList.Count)
                    {
                        gostList[ghostIndex].SetX(x);
                        gostList[ghostIndex].SetY(y);
                        ghostIndex++;
                    }
                }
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
 
    
    
    private async Task SetTemporaryStateAsync(List<GosthViewModel> gostList)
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


    
}