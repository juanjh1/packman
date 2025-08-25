using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Timers;
using Packman.Interfaces;
using Packman.ViewModels;

namespace Packman.ViewModels;
public class BoardViewModel
{
    private PacmanViewModel pacmanViewModel { set; get; }
    
    private List<GosthViewModel>  gostList { set; get; }
    
    private Dictionary<int, string> _actions;
    public (int rows, int cols) size {get; set;}
    private delegate string Move(int[,] map,Dictionary<int, string> actions );
    
    public bool VunerableState { get; private set; }
    private Timer timer;

    
    
    private int[,] map = new int[,]
    {
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    {1,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,1},
    {1,0,0,0,0,0,0,3,3,3,3,3,3,3,3,0,0,0,2,2,2,2,0,0,0,0,0,1},
    {1,0,0,2,2,2,2,3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,2,2,2,2,0,0,0,1,1,7,7,1,1,0,0,0,0,0,2,2,0,0,0,0,1},
    {1,0,0,2,2,0,0,0,0,0,1,5,5,5,5,1,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,3,3,3,3,3,3,3,3,3,3,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,0,0,2,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,0,1},
    {1,0,0,1,1,1,1,1,0,0,2,0,0,0,0,1,1,1,1,1,1,1,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,0,0,0,0,2,2,2,0,0,0,2,2,2,2,2,2,2,2,2,2,0,0,0,0,0,0,1},
    {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    };
    
    public BoardViewModel( PacmanViewModel pacmanController, List<GosthViewModel> gosthController )
    {  
         size = (map.GetLength(0), map.GetLength(1));
         pacmanViewModel = pacmanController; 
         gostList = gosthController;
         VunerableState = false;
         pacmanViewModel.SetX(1);
         pacmanViewModel.SetY(1);
         _actions = new Dictionary<int, string>();
         _actions[1] = "N";
         _actions[2] = "S";
         _actions[5] = "G";
         _actions[3] = "P";
         
         LinkGhostsToMap();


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

        int lastx = pacmanViewModel.GetX();
        int lasty = pacmanViewModel.GetY();
        
        string descriptor = move( map, _actions );
        
        
        if (!descriptor.Contains("N"))
        {
            DeleteElement(lastx, lasty);
        }

        if ( descriptor.Contains("P"))
        {
            SetTemporaryStateAsync();
        }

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
    
    
    public async Task SetTemporaryStateAsync()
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
    
    public void LinkGhostsToMap()
    {
        int rows = map.GetLength(0);
        int cols = map.GetLength(1);

        int ghostIndex = 0;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                if (map[y, x] == 5) 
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

    
}