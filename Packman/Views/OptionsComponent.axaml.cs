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
        if (_dvm.IsDarkmodeOn)
        {
            app.RequestedThemeVariant = ThemeVariant.Light;
            return;
        }
         
        app.RequestedThemeVariant = ThemeVariant.Dark;
        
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