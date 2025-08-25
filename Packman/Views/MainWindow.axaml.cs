using Avalonia.Controls;
using Packman.ViewModels;
namespace Packman.Views;

public partial class MainWindow : Window
{
    private AudioViewModel _audioViewModel;
    public MainWindow()
    {
        InitializeComponent();
        MainContent.Content = new MenuComponent();
        _audioViewModel = new AudioViewModel();
        _audioViewModel.Play(@"Assets\Background.mp3");
    }
 
    
    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
       _audioViewModel.Stop();
    }
}