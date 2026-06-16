using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace DIStudy.MoleClicker.Student
{
    public class MyGameHudController : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI m_ScoreText;

        [SerializeField]
        private TextMeshProUGUI m_BestScoreText;

        [SerializeField]
        private TextMeshProUGUI m_TimerText;

        [SerializeField]
        private TextMeshProUGUI m_StatusText;

        [SerializeField]
        private Button m_RestartButton;

        private IScoreService m_Score;
        private MyGameDirector m_Director;

        [Inject]
        public void Construct(IScoreService score, MyGameDirector director)
        {
            m_Score = score;
            m_Director = director;
        }

        private void Start()
        {
            if (m_Score == null)
                return;

            m_Score.ScoreChanged += OnScoreChanged;
            m_Director.TimeChanged += OnTimeChanged;
            m_Director.BestScoreChanged += OnBestScoreChanged;
            m_Director.GameOver += OnGameOver;

            if (m_RestartButton != null)
                m_RestartButton.onClick.AddListener(OnRestartClicked);

            OnScoreChanged(m_Score.CurrentScore);
            OnBestScoreChanged(m_Director.BestScore);
        }

        private void OnDestroy()
        {
            if (m_Score != null)
                m_Score.ScoreChanged -= OnScoreChanged;
            if (m_Director != null)
            {
                m_Director.TimeChanged -= OnTimeChanged;
                m_Director.BestScoreChanged -= OnBestScoreChanged;
                m_Director.GameOver -= OnGameOver;
            }
        }

        private void OnScoreChanged(int score)
        {
            if (m_ScoreText != null)
                m_ScoreText.text = $"점수: {score}";
        }

        private void OnBestScoreChanged(int best)
        {
            if (m_BestScoreText != null)
                m_BestScoreText.text = $"최고: {best}";
        }

        private void OnTimeChanged(float timeRemaining)
        {
            if (m_TimerText != null)
                m_TimerText.text = $"남은 시간: {Mathf.CeilToInt(timeRemaining)}";
        }

        private void OnGameOver(int score, int best)
        {
            if (m_StatusText != null)
                m_StatusText.text = $"게임 종료!  점수 {score} / 최고 {best}\n'다시 시작'으로 새 판을 시작하세요.";
        }

        private void OnRestartClicked()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
        }
    }
}
