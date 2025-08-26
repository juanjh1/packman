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
    public ScoreComponent(DarkmodeViewModel dvm)
    {
        InitializeComponent();
        _dvm = dvm;
    }
    
    
    private void Menu(object? sender, RoutedEventArgs e)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content = new MenuComponent(_dvm);
    }


}