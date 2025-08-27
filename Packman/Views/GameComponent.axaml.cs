using System;
using System.Collections.Generic;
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
    private BoardViewModel board;
    private PackmanViewModel _packmanManager;
    private DarkmodeViewModel _dvm;
    public  GameComponent( DarkmodeViewModel darkmodeViewModel)
    {
        InitializeComponent();
        _dvm = darkmodeViewModel;
        _packmanManager = new PackmanViewModel();
        DataContext = _packmanManager;
        List<GosthViewModel>  gosthViewModels = new List<GosthViewModel>();
        gosthViewModels.Add(new GosthViewModel(Brushes.Cyan));
        gosthViewModels.Add(new GosthViewModel(Brushes.Red));
        gosthViewModels.Add(new GosthViewModel(Brushes.Coral));
        gosthViewModels.Add(new GosthViewModel(Brushes.Pink));
        board = new BoardViewModel(_packmanManager,  gosthViewModels);
        DrawNewBlocks();
    }

    private async void InputElement_OnKeyDown(object? sender, KeyEventArgs e)
    {
        GetCanvas().Children.Clear();
        
        bool gameOver  = false;
        
        switch (e.Key)
        {   
            case Key.Left:
                gameOver = board.PacmanLeft();
                break;
            case Key.Right:
                gameOver= board.PacmanRight();
                break;
            case Key.Up:
               gameOver=  board.PacmanUp();
                break;
            case Key.Down:
                gameOver =board.PacmanDown();
                break;
        }

        if (gameOver)
        {
            var modal = new GameOver(new ScoreViewModel(), _packmanManager.Score, _dvm);
            await modal.ShowDialog((Window)this.VisualRoot);
            BackToMenu();
        }
        
        DrawNewBlocks();

    }

    private void BackToMenu()
    { 
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new MenuComponent(_dvm);
    }
    
    private async void GoToMenu(object? sender, RoutedEventArgs e)
    {
        if (_packmanManager.Score > 0)
        {
            var modal = new ScoreWindow(_packmanManager.Score);
            await modal.ShowDialog((Window)this.VisualRoot);
        }  
        BackToMenu();
    }

    public Canvas GetCanvas()
    {
      return this.FindControl<Canvas>("GameCanvas");
        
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
    
    private void SetShape(Shape shape, double cellWidth, double cellHeight,int row, int col, Canvas canvas)
    {
        Canvas.SetLeft(shape, col * cellWidth);
        Canvas.SetTop(shape, row * cellHeight);
        canvas.Children.Add(shape);
    }
    private void DrawBlock(double cellWidth, double cellHeight,int row, int col, Canvas canvas, IImmutableSolidColorBrush Color)
    {
        Rectangle rect = NewBlock(cellWidth, cellHeight, Color);
        SetShape(rect, cellWidth, cellHeight, row, col, canvas);
    }
    
    public void DrawNewElipse(double cellWidth, double cellHeight,int row, int col, Canvas canvas, IImmutableSolidColorBrush Color, int divsize = 1)
    {
        if (divsize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(divsize));
        }
        
        Ellipse ellipse = NewEllipse(cellWidth/divsize, cellHeight / divsize, Color);
        SetShape(ellipse, cellWidth, cellHeight, row, col, canvas);
    }
    
    private Ellipse NewEllipse(double Width, double Height,IImmutableSolidColorBrush Color)
    {
        return new Ellipse()
        {
            Width = Width,
            Height =  Height,
            Fill = Color
        };

    }

    public void DrawNewBlocks()
    {
        double cellWidth  = 400.0 / board.Size.cols;
        double cellHeight = 400.0 / board.Size.rows;

        Canvas canvas = GetCanvas();

        for (int row = 0; row < board.Size.rows; row++)
        {
            for (int col = 0; col < board.Size.cols; col++)
            {
                if (board.GetType(col, row) == 1) { DrawBlock(cellWidth, cellHeight, row, col, canvas, Brushes.MediumBlue); }
                if (board.GetType(col, row) == 2) { DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Firebrick, 2); }
                if (board.GetType(col, row) == 7) { DrawBlock(cellWidth, cellHeight, row, col, canvas, Brushes.Magenta);}
                if (board.GetType(col, row) == 4){ DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Yellow);}
                if (board.GetType(col, row) == 5){ DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Black);}
                if (board.GetType(col, row) == 3) { DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Firebrick); }

            }
        }

    }


}