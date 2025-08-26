using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Packman.ViewModels;
using ReactiveUI;

using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;

namespace Packman.Views;


public partial class OptionsComponent : UserControl
{
    DarkmodeViewModel _dvm;
    public OptionsComponent(DarkmodeViewModel dvm)
    {
        InitializeComponent();
        DataContext = dvm;
        _dvm = dvm;
    }
    
    
    public void ChangeTheme( object? sender, RoutedEventArgs e)
    {
        var app = Application.Current;
        app.RequestedThemeVariant = app.RequestedThemeVariant == ThemeVariant.Dark
            ? ThemeVariant.Light
            : ThemeVariant.Dark;
        _dvm.IsDarkmodeOn = !_dvm.IsDarkmodeOn;
        
    }


    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void Menu(object? sender, RoutedEventArgs e)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new MenuComponent(_dvm);
    }


}