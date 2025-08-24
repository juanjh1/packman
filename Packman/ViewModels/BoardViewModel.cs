using System.Collections.Generic;

namespace Packman.Models;

public class BoardViewModel
{
    public List<Block> Blocks { get; } = new List<Block>();

    public void addBlock(double x, double y, double width, double height)
    {
        Blocks.Add(new Block() { X = x, Y = y, Width = width, Height = height });
    }
}