namespace Packman.ViewModels;
using ReactiveUI; 
using System.Reactive;


public class DarkmodeViewModel:  ReactiveObject
{
    private bool _isDarkmodeOn;

    public bool IsDarkmodeOn
    {
        get => _isDarkmodeOn;
        set => this.RaiseAndSetIfChanged(ref _isDarkmodeOn, value);
    }
    public ReactiveCommand<bool, bool> SetDarkModeCommand{ get; set; }
    public DarkmodeViewModel()
    {
        _isDarkmodeOn = false; 

        SetDarkModeCommand = ReactiveCommand.Create<bool, bool>(isDark =>
        {
            IsDarkmodeOn = isDark;
            return IsDarkmodeOn;
        });

    }
}