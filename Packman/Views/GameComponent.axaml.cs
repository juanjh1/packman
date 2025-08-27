using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using  Packman.ViewModels;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;
using Packman.Enums;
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
        List<GhostViewModel>  gosthViewModels = new List<GhostViewModel>();
        gosthViewModels.Add(new GhostViewModel(Brushes.Cyan));
        gosthViewModels.Add(new GhostViewModel(Brushes.Red));
        gosthViewModels.Add(new GhostViewModel(Brushes.Coral));
        gosthViewModels.Add(new GhostViewModel(Brushes.Pink));
        board = new BoardViewModel(_packmanManager,  gosthViewModels);
        board.RequestRender += OnRenderRequested;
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
    private void OnRenderRequested(){ DrawCanvas();}
    
    private void DrawCanvas()
    {
        GetCanvas().Children.Clear();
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
    
    public void DrawNewElipse(double cellWidth, double cellHeight, int row, int col, Canvas canvas, IImmutableSolidColorBrush color, int divSize = 1)
    {
        if (divSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(divSize));

        double ellipseWidth = cellWidth / divSize;
        double ellipseHeight = cellHeight / divSize;

        Ellipse ellipse = new Ellipse()
        {
            Width = ellipseWidth,
            Height = ellipseHeight,
            Fill = color
        };

        double x = col * cellWidth + (cellWidth - ellipseWidth) / 2;
        double y = row * cellHeight + (cellHeight - ellipseHeight) / 2;

        Canvas.SetLeft(ellipse, x);
        Canvas.SetTop(ellipse, y);

        canvas.Children.Add(ellipse);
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

                switch (board.GetType(col, row))
                {
                    case (int) CellType.Wall:
                        DrawBlock(cellWidth, cellHeight, row, col, canvas, Brushes.MediumBlue);
                        break;
                    case (int) CellType.Ghost:
                        DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Black);
                        break;
                    case (int) CellType.GhostWall:
                        DrawBlock(cellWidth, cellHeight, row, col, canvas, Brushes.Magenta);
                        break;
                    case (int) CellType.Packman:
                        DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Yellow);
                        break;
                    case (int) CellType.SmallFruit:
                        DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Firebrick, 3);
                            break;
                    case  (int) CellType.SuperFruit:
                        DrawNewElipse(cellWidth, cellHeight, row, col, canvas, Brushes.Firebrick, 2);
                        break;
                    case (int) CellType.Empty:
                        break;
                }

               

            }
        }

    }


}