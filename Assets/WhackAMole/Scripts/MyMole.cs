using System;
using System.Collections;
using UnityEngine;
using VContainer;

namespace DIStudy.MoleClicker.Student
{
    public class MyMole : MonoBehaviour
    {
        [SerializeField]
        private AudioClip m_CollectClip;

        [SerializeField]
        private float m_RiseHeight = 1f;

        [SerializeField]
        private float m_RiseDuration = 0.25f;

        private IScoreService m_Score;
        private IAudioService m_Audio;
        private MyGameConfig m_Config;
        private bool m_Collected;

        public event Action<MyMole> Collected;

        [Inject]
        public void Construct(IScoreService score, IAudioService audio, MyGameConfig config)
        {
            m_Score = score;
            m_Audio = audio;
            m_Config = config;
        }

        public IEnumerator Start()
        {
            Vector3 targetPos = transform.position;
            Vector3 startPos = targetPos - Vector3.up * m_RiseHeight;
            transform.position = startPos;

            float elapsed = 0f;
            while (elapsed < m_RiseDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / m_RiseDuration);
                float eased = 1f - Mathf.Pow(1f - t, 3f); // ease-out: 빠르게 튀어나옴
                transform.position = Vector3.Lerp(startPos, targetPos, eased);
                yield return null;
            }
            transform.position = targetPos;

            yield return new WaitForSeconds(m_Config.MoleLifeTime);
            Disappear();
        }

        private void Disappear()
        {
            if (m_Collected)
                return;
            m_Collected = true;
            Collected?.Invoke(this);
            StartCoroutine(SinkAndDestroy());
        }

        public void Collect()
        {
            if (m_Collected)
                return;

            if (m_Score == null)
            {
                Debug.LogWarning("[Mole] 주입되지 않았습니다 — IObjectResolver.Instantiate로 생성했는지 확인하세요.");
                return;
            }

            m_Collected = true;
            m_Score.Add(m_Config.MoleValue);
            m_Audio.PlaySoundEffect(m_CollectClip);
            Collected?.Invoke(this);
            StartCoroutine(SinkAndDestroy());
        }

        private IEnumerator SinkAndDestroy()
        {
            Vector3 startPos = transform.position;
            Vector3 endPos = startPos - Vector3.up * m_RiseHeight;

            float elapsed = 0f;
            while (elapsed < m_RiseDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / m_RiseDuration);
                float eased = t * t * t; // ease-in: 빠르게 빨려들어감
                transform.position = Vector3.Lerp(startPos, endPos, eased);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
