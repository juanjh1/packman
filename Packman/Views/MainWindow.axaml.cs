using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Packman.ViewModels;
namespace Packman.Views;

public partial class MainWindow : Window
{
    private AudioViewModel _audioViewModel;
    private DarkmodeViewModel _dvm;
    public MainWindow()
    {   
        InitializeComponent();
        _dvm = new DarkmodeViewModel();
        _dvm.IsDarkmodeOn =  DarkMode();
        MainContent.Content = new MenuComponent(_dvm);
        _audioViewModel = new AudioViewModel();
        _audioViewModel.Play(@"Assets\Background.mp3");
    }
 
    
    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
       _audioViewModel.Stop();
    }

    private bool DarkMode()
    {
        var app = Application.Current;
        Console.WriteLine(app.RequestedThemeVariant.Equals(ThemeVariant.Dark) );
        return app.RequestedThemeVariant == ThemeVariant.Dark;

    }
}