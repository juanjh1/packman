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

    public OptionsComponent()
    {
        InitializeComponent();      
        
        var viewModel = new DarkmodeViewModel();

        this.DataContext = viewModel;

        viewModel.WhenAnyValue(vm => vm.IsDarkmodeOn)
            .Subscribe(this.ChangeStyle);
          
    }
    
    
    public void ChangeStyle( bool isdarkmode)
    {
        ThemeVariant  theme = (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow
            .ActualThemeVariant;
        
        Console.WriteLine(isdarkmode);
        
       //if (theme.ToString() == "Dark")
       //{
       //   return true;
       //}

       //return false;
    }


    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void Menu(object? sender, RoutedEventArgs e)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new MenuComponent();
    }
}