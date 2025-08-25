using System;
using System.Collections.Generic;
using System.Drawing;
using Packman.Interfaces;
using Packman.ViewModels;
namespace Packman.Models;


public class BoardViewModel
{
    private PacmanViewModel pacmanViewModel { set; get; }
    
    private int[,] map = new int[,]
{
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    {1,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,1,1,7,1,1,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,1,5,5,5,1,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},

};
    public (int rows, int cols) size {get; set;}
    public delegate void Move();
    public BoardViewModel( PacmanViewModel pacmanController)
    {  
         size = (map.GetLength(0), map.GetLength(1));
         pacmanViewModel = pacmanController; 
         pacmanViewModel.SetX(1);
         pacmanViewModel.SetY(1);
    }
    
    private void DeleteElement(int x, int y)
    {
        map[y, x] = 0;
    }

    private void SetPacmanOnMap(int x, int y)
    {
        map[y, x] = 4;
    }

    private void MovePackman(Move move)
    {
        
        DeleteElement(pacmanViewModel.GetX(), pacmanViewModel.GetY());
        move();
        SetPacmanOnMap(pacmanViewModel.GetX(), pacmanViewModel.GetY());
    }

    
    public void PacmanUp()
    {   
        MovePackman(pacmanViewModel.Up);
        
    }

    public void PacmanDown()
    {   
        MovePackman(pacmanViewModel.Down);
    }

    public void PacmanLeft()
    {
        
        MovePackman(pacmanViewModel.Left);
        
    }

    public void PacmanRight()
    {
        MovePackman(pacmanViewModel.Right);
        
    }


    public int  GetType(int x , int y)
    {
        return map[y, x];
    }
    
    
}