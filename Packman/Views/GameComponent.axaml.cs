using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using  Packman.ViewModels;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;
using Packman.Models;

namespace Packman.Views;

public partial class GameComponent : UserControl
{   
    PacmanViewModel pacmanViewModel = new PacmanViewModel();
    BoardViewModel board = new BoardViewModel();
    public GameComponent()
    {
        InitializeComponent();
        LoadBloks();
        DrawBloks();
        DrawNewPacman();

    }

    private void InputElement_OnKeyDown(object? sender, KeyEventArgs e)
    {
        GetCanvas().Children.Clear();
        
        switch (e.Key)
        {
            case Key.Left:
                pacmanViewModel.SetX(pacmanViewModel.GetX() + -5);
                break;
            case Key.Right:
                pacmanViewModel.SetX(pacmanViewModel.GetX() + 5);
                break;
            case Key.Up:
                Console.WriteLine("Up");
                break;
            case Key.Down:
                Console.WriteLine("down");
                break;
        }
        DrawBloks();
        DrawNewPacman();
    }


    private void GoToMenu(object? sender, RoutedEventArgs e)
    {
        if (pacmanViewModel.GetPoints() == 0)
        {
            
        }
        
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new MenuComponent();
        
    }

    public Canvas GetCanvas()
    {
      return this.FindControl<Canvas>("GameCanvas");
        
    }

    private Ellipse NewPackManEllipse()
    {
        return new Ellipse()
        {
            Width = pacmanViewModel.GetWidth(),
            Height =  pacmanViewModel.GetHeight(),
            Fill = Brushes.Yellow
        };

    }


    public void DrawNewPacman()
    {
        Ellipse ellipse = NewPackManEllipse();
        Canvas.SetLeft(ellipse, pacmanViewModel.GetX());
        Canvas.SetTop(ellipse, pacmanViewModel.GetY());
        GetCanvas().Children.Add(ellipse);
    }

    public void LoadBloks()
    {
        board.addBlock(0,0,400,15);
        board.addBlock(0,385,400,15);
        board.addBlock(0,0,15,400);
        board.addBlock(385,0,15,400);
    }
    
    
    private  Rectangle  NewBlock(double Width, double Height,IImmutableSolidColorBrush Color )
    {
        return new Rectangle
        {
            Width = Width,
            Height = Height,
            Fill = Color
        };

    }

    private void DrawBloks()
    {   
        Canvas canva = GetCanvas();
        foreach (var boardBlock in board.Blocks)
        {
            Rectangle rect = NewBlock(boardBlock.Width, boardBlock.Height, boardBlock.Color);

            Canvas.SetLeft(rect, boardBlock.X);
            Canvas.SetTop(rect, boardBlock.Y);
            canva.Children.Add(rect);
        }
    }
    
    
}