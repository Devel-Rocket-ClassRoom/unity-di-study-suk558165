using System;
using UnityEngine;
using VContainer.Unity;

namespace DIStudy.MoleClicker.Student
{
    public sealed class MyGameDirector : IStartable, ITickable, IDisposable
    {
        private readonly IScoreService m_Score;
        private readonly ISaveService m_Save;
        private readonly MyGameConfig m_Config;
        private readonly MyMoleSpawner m_Spawner;

        private float m_Elapsed;
        private float m_TimeRemaining;

        public int BestScore { get; private set; }

        public event Action<float> TimeChanged;
        public event Action<int> BestScoreChanged;
        public event Action<int, int> GameOver;

        public MyGameDirector(IScoreService score, ISaveService save, MyGameConfig config, MyMoleSpawner spawner)
        {
            m_Score = score;
            m_Save = save;
            m_Config = config;
            m_Spawner = spawner;
        }

        public void Start()
        {
            m_TimeRemaining = m_Config.GameTime;
            m_Score.Restore(0);
            BestScore = m_Save.LoadBestScore();
        }

        public void Tick()
        {
            if (m_TimeRemaining <= 0f)
                return;

            m_TimeRemaining -= Time.deltaTime;
            TimeChanged?.Invoke(m_TimeRemaining);

            if (m_TimeRemaining <= 0f)
            {
                m_Spawner.StopSpawning();
                int best = m_Save.LoadBestScore();
                if (m_Score.CurrentScore > best)
                {
                    best = m_Score.CurrentScore;
                    BestScore = best;
                    m_Save.SaveBestScore(best);
                    BestScoreChanged?.Invoke(best);
                }
                GameOver?.Invoke(m_Score.CurrentScore, best);
                return;
            }

            m_Elapsed += Time.deltaTime;
            if (m_Elapsed < m_Config.AutoSaveInterval)
                return;

            m_Elapsed = 0f;
            m_Save.SaveScore(m_Score.CurrentScore);
            Debug.Log($"[GameDirector] 자동 저장 — {m_Score.CurrentScore}점");
        }

        public void Dispose()
        {
            m_Save.SaveScore(m_Score.CurrentScore);
            Debug.Log($"[GameDirector] 스코프 폐기 — 마지막 점수 {m_Score.CurrentScore}점 저장");
        }
    }
}
