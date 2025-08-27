using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using Packman.Services;

namespace Packman.ViewModels;
using Models;

public class ScoreViewModel
{
    
    private readonly FileService fileService = new FileService();

    public ObservableCollection<Player> Players { get; set; }

    public ScoreViewModel()
    {
        Players = Scores();
        Players.Add(new Player { Name = "TEST", Score = 9999 });
    }
    
    private void SaveScoreBasic(string entry)
    {
        string content = LoadScore();
        content = content + entry;
        string [] rawScores = content.Split('\n');
        
        List<(int score , string name )> scores = new List<(int score , string name)>();


        foreach (string line in rawScores)
        {
            string[] parts = line.Split(',');
            if (parts.Length < 2) continue; 

            string name = parts[0].Trim();
            if (!int.TryParse(parts[1].Trim(), out int scoreProcess))
                continue; 

            bool inserted = false;
            for (int i = 0; i < scores.Count; i++)
            {
                if (scoreProcess > scores[i].score)
                {
                    scores.Insert(i, (scoreProcess, name));
                    inserted = true;
                    break;
                }
            }

            if (!inserted)
            {
                scores.Add((scoreProcess, name));
            }
        }

        string final = "";
        foreach (var score in scores)
        {
                final += score.name+","+score.score + "\n";
        }
        
        fileService.WriteFile("score.txt",  final);
    }  

    public string LoadScore()
    {
        var content = fileService.ReadFile("score.txt");
   
        return content;
    }

    public ObservableCollection<Player> Scores()
    {
        string[] rawScores = LoadScore().Split("\n");

        ObservableCollection<Player> scores = new ObservableCollection<Player>();
        
        foreach (var line in rawScores)
        {
            if (string.IsNullOrWhiteSpace(line)) 
                continue; 

            string[] data = line.Split(',');
            if (data.Length < 2) 
                continue; 

            string name = data[0].Trim();
            if (!int.TryParse(data[1].Trim(), out int points))
                continue; 

            scores.Add(new Player
            {
                Name = name,
                Score = points
            });
        }

        return scores;
    }


    public void SaveScore(string nickName, string score)
    {
        if (nickName == null)
        {
            nickName = "Anonymous";
        }
        string final = nickName +","+score+"\n";
        
        this.SaveScoreBasic(final);
    }
}