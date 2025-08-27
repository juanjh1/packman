using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Packman.Views;
using Packman.ViewModels;

public partial class GameOver : Window
{
    private ScoreViewModel _vm;
    private int _score;
    private DarkmodeViewModel _dvm;
    public GameOver(ScoreViewModel vm, int score,DarkmodeViewModel  dvm )
    {
        InitializeComponent();
        _vm = vm;
        _score = score;
        DataContext = _vm;
        Score.Content = _score.ToString();
        _dvm = dvm;

    }
    private void Save(object? sender, RoutedEventArgs e)
    {
        string nickName= NickName.Text;
        string score = _score.ToString();
        _vm.SaveScore(nickName, score);
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new MenuComponent(_dvm);
        this.Close();
    }
    
    private void PlayAgain(object? sender, RoutedEventArgs e)
    {
        this.Close(); 
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            var main = (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime).MainWindow;
            main.FindControl<ContentControl>("MainContent").Content = new GameComponent(_dvm);
        });
    }

    
}