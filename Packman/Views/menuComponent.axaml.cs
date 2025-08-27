using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Packman.ViewModels;

namespace Packman.Views;

public partial class MenuComponent : UserControl
{
    DarkmodeViewModel _dvm;
    public MenuComponent( DarkmodeViewModel darkmodeViewModel)
    {   
        InitializeComponent();
        _dvm = darkmodeViewModel;
    }


    private void Play(object? sender, RoutedEventArgs e)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new GameComponent(_dvm);
    }


    private void Exit(object? sender, RoutedEventArgs e)
    {
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime).Shutdown();
    }

    private void Options(object? sender, RoutedEventArgs e)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new OptionsComponent(_dvm);
    }


    private void Score (object? sender, RoutedEventArgs e)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new ScoreComponent(_dvm, new ScoreViewModel());
    }
}