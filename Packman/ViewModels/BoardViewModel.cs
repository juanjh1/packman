using System.Collections.Generic;
using Packman.Interfaces;
using Packman.ViewModels;
namespace Packman.Models;


public class BoardViewModel
{   
    PacmanViewModel pacmanViewModel = new PacmanViewModel();
    public List<IMapElement> MapElements { get; set; } = new List<IMapElement>();

    public void AddElement(double x, double y, double width, double height)
    {
        
    }

    public void GeneratMap(int row, int columns, double area)
    {
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                if (i == 0 || i == row - 1 || j == 0 || j == columns - 1)
                {
                    MapElements.Add(new Block()
                    {
                        X = j * area,
                        Y = i * area,
                        Width = area,
                        Height = area
                    });
                }
            }
        }
       
    }
    
    
}