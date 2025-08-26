using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Packman.ViewModels;
using ReactiveUI; 
using System.Reactive;


public class DarkmodeViewModel:  INotifyPropertyChanged
{
    private bool _isDarkmodeOn;

    public bool IsDarkmodeOn
    {
        get { return _isDarkmodeOn; }
        set
        {
            if (_isDarkmodeOn != value)
            {
                _isDarkmodeOn = value;
                OnPropertyChanged();
            }
        }
    }
    
    public DarkmodeViewModel()
    {
        _isDarkmodeOn = true;
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}