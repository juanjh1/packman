namespace Packman.Models;
using Avalonia;
using Avalonia.Media;
using Avalonia.Controls.Shapes;
public class Block
{   
     public double X { get; set; }
     public double Y { get; set; }
     public double Width { get; set; }
     public double Height { get; set; }
     public IImmutableSolidColorBrush Color { get; set; } = Brushes.Blue;

  
     
}