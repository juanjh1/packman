using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Packman.Views;
using Packman.ViewModels;

public partial class ScoreComponent : UserControl
{
    private DarkmodeViewModel _dvm;
    private ScoreViewModel _svm;
    public ScoreComponent(DarkmodeViewModel dvm, ScoreViewModel svm)
    {
        InitializeComponent();
        _dvm = dvm;
        _svm = svm;
        DataContext = _svm;

    }
    
    
    private void Menu(object? sender, RoutedEventArgs e)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new MenuComponent(_dvm);
    }


}