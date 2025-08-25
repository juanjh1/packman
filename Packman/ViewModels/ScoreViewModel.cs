using System.Data;
using Packman.Services;

namespace Packman.ViewModels;

public class ScoreViewModel
{
    
    private readonly FileService fileService = new FileService();

  

    public void SaveScore(string nickName)
    {
        string content = LoadScore();
        fileService.WriteFile("score.txt",  content + nickName);
    }

    public string LoadScore()
    {
        var content = fileService.ReadFile("score.txt");
   
        return content;
    }
}