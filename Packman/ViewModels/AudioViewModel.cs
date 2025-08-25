namespace Packman.ViewModels;
using Services;
public class AudioViewModel
{
    AudioService _audioService;

    public AudioViewModel()
    {
        _audioService = new AudioService();
    }


    public void Play(string audioFile)
    {
        _audioService.PlayBackgroundMusic(audioFile);
    }

    public void Stop()
    {
        _audioService.Stop();
    }
}