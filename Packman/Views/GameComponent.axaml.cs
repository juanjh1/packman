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
        
        board.GeneratMap(20,20, 20);
        DrawNewPacman();
        DrawNewBlocks();

    }

    private void InputElement_OnKeyDown(object? sender, KeyEventArgs e)
    {
        GetCanvas().Children.Clear();
        int step = 5;
        switch (e.Key)
        {
            case Key.Left:
                pacmanViewModel.Left(step);
                break;
            case Key.Right:
                pacmanViewModel.Right(step);
                break;
            case Key.Up:
                pacmanViewModel.Up(step);
                break;
            case Key.Down:
                pacmanViewModel.Down(step);
                break;
        }
        DrawNewBlocks();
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


    
    
    private  Rectangle  NewBlock(double Width, double Height,IImmutableSolidColorBrush Color )
    {
        return new Rectangle
        {
            Width = Width,
            Height = Height,
            Fill = Color
        };

    }

        
    public void DrawNewBlocks()
    {
        foreach (var boardMapElement in board.MapElements)
        {
            Rectangle rect = NewBlock(boardMapElement.Width, boardMapElement.Height, boardMapElement.Color);
            Canvas.SetLeft(rect, boardMapElement.X);
            Canvas.SetTop(rect, boardMapElement.Y);
            GetCanvas().Children.Add(rect);
        }
        
    }

    
    
}