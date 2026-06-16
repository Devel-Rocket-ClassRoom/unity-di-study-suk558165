using System;
using UnityEngine;

namespace DIStudy.MoleClicker.Student
{
    public sealed class MyPlayerPrefsSaveService : ISaveService
    {
        private const string ScoreKey = "DIStudy.MoleClicker.Score";
        private const string BestScoreKey = "DIStudy.MoleClicker.BestScore";

        public event Action<int> Saved;

        public int LoadScore()
        {
            return PlayerPrefs.GetInt(ScoreKey, 0);
        }

        public void SaveScore(int score)
        {
            PlayerPrefs.SetInt(ScoreKey, score);
            PlayerPrefs.Save();
            Saved?.Invoke(score);
        }

        public int LoadBestScore()
        {
            return PlayerPrefs.GetInt(BestScoreKey, 0);
        }

        public void SaveBestScore(int score)
        {
            PlayerPrefs.SetInt(BestScoreKey, score);
            PlayerPrefs.Save();
        }
    }
}
