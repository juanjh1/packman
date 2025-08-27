using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Tmds.DBus.Protocol;

namespace Packman.Services;

public class SceneManager
{
    
    
    Dict<string, UserControl> _controls ;
    public SceneManager(Dict<string, UserControl> userControls)
    {
       _controls = userControls; 
    }
    
    public void ChangeScene(string scene)
    {
        (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            .MainWindow.FindControl<ContentControl>("MainContent").Content  =  _controls[scene];
    }
}