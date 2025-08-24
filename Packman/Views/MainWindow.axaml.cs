using Avalonia.Controls;
using NAudio.Wave;
namespace Packman.Views;

public partial class MainWindow : Window
{   
    private IWavePlayer outputDevice;
    private AudioFileReader audioFile;
    public MainWindow()
    {
        InitializeComponent();
        MainContent.Content = new MenuComponent();
        //PlayBackgroundMusic();
    }
    private void PlayBackgroundMusic()
    {
        outputDevice = new WaveOutEvent();
        audioFile = new AudioFileReader(@"C:\Users\diazc\RiderProjects\Packman\Packman\Assets\Background.mp3");

        outputDevice.Init(audioFile);
        outputDevice.Play();
    }
}