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
        set { 
        {
                _isDarkmodeOn = value;
                OnPropertyChanged();

            OnPropertyChanged();
        }}
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }


}