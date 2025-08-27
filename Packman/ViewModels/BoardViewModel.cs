using System;
using System.Collections.Generic;
using Packman.Models;


namespace Packman.ViewModels;
public class BoardViewModel
{
    private PackmanViewModel _packman;
    
    
    private List<GosthViewModel>  gostList { set; get; }
    
    private Dictionary<int, string> _actions; 
   
    public (int rows, int cols) Size {get; }
    private Board _board;
    
    public  BoardViewModel( PackmanViewModel packmanController, List<GosthViewModel> gosthController )
    {  
         
         
         _board = new Board(new int[,]
         {
             {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
             {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
             {1,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,1},
             {1,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,1},
             {1,0,0,0,0,0,0,3,3,3,3,3,3,3,3,0,0,0,2,2,2,2,0,0,0,0,0,1},
             {1,0,0,2,2,2,2,3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
             {1,0,0,2,2,2,2,0,0,0,1,1,7,7,1,1,0,0,0,0,0,2,2,0,0,0,0,1},
             {1,0,0,2,2,0,0,0,0,0,1,5,5,5,5,1,0,0,0,0,0,0,0,0,0,0,0,1},
             {1,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,1},
             {1,0,0,0,0,3,3,3,3,3,3,3,3,3,3,0,0,0,0,0,0,0,0,0,0,0,0,1},
             {1,0,0,1,1,1,1,1,0,0,2,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,0,1},
             {1,0,0,1,1,1,1,1,0,0,2,0,4,0,0,1,1,1,1,1,1,1,0,0,0,0,0,1},
             {1,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
             {1,0,0,0,0,2,2,2,0,0,0,2,2,2,2,2,2,2,2,2,2,0,0,0,0,0,0,1},
             {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
             {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
         });
         
         _packman = packmanController; 
         gostList = gosthController;
         _actions = new Dictionary<int, string>();
         (int x, int y)? initial_position =_board.LinkPackmanMap(_packman);
         _board.intialPosition = initial_position;
         _board.LinkGhostsToMap(gostList);
         Size =  _board.Size;
    }
    
    
    
    public bool PacmanUp()
    {   
        return _board.MovePackman(_packman.Up, _packman, gostList);
        
    }

    public bool PacmanDown()
    {   
        return _board.MovePackman(_packman.Down,_packman, gostList);
    }

    public bool PacmanLeft()
    {
        
        return _board.MovePackman(_packman.Left, _packman, gostList);
        
    }

    public bool PacmanRight()
    {
        return _board.MovePackman(_packman.Right, _packman, gostList);
        
    }

    public int GetType(int x, int y)
    {
        return _board.GetType(x, y);
    }
    
}