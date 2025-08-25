using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Packman.ViewModels;
namespace Packman.Views;

public partial class ScoreWindow : Window
{   
    private ScoreViewModel vm;
    private int Score;
    public ScoreWindow(int UserScore)
    {
        InitializeComponent();
        this.Score = UserScore;
        vm = new ScoreViewModel();
        
    }

    private void Save(object? sender, RoutedEventArgs e)
    {
        string nickName= NickName.Text;
        string score = Score.ToString();
        string final = nickName +","+score+"\n";
        vm.SaveScore(final);
        
        this.Close();
        
    }
}