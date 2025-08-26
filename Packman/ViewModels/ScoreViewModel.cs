using System.Collections.Generic;
using System.Data;
using Packman.Services;

namespace Packman.ViewModels;

public class ScoreViewModel
{
    
    private readonly FileService fileService = new FileService();

  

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

    public List<(string name, int score)> Scores()
    {
        string[] rawScores = LoadScore().Split("\n");

        List<(string name, int score)> scores = new List<(string name, int score)>();

        for (int score = 0; score < rawScores.Length; score++)
        {
            string[] data = rawScores[score].Split(',');
            string name = data[0] ;
            int points = int.Parse(data[1]);
            scores.Add((name, points));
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