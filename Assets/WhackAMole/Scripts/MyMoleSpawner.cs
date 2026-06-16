using System.Collections;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using System.Collections.Generic;

namespace DIStudy.MoleClicker.Student
{
    public class MyMoleSpawner : MonoBehaviour
    {
        [SerializeField]
        private MyMole m_MolePrefab;

        [SerializeField]
        private Transform[] m_Slots;

        private IObjectResolver m_Resolver;
        private MyGameConfig m_Config;

        private bool[] m_Occupied;
        private bool m_GameOver;

        [Inject]
        public void Construct(IObjectResolver resolver, MyGameConfig config)
        {
            m_Resolver = resolver;
            m_Config = config;
        }

        private IEnumerator Start()
        {
            yield return null;

            m_Occupied = new bool[m_Slots.Length];
            if (m_MolePrefab == null)
            {
                Debug.LogWarning("[MoleSpawner] Mole 프리팹이 연결되지 않았습니다.");
                yield break;
            }

            if (m_Resolver == null)
            {
                Debug.LogWarning("[MoleSpawner] 주입되지 않았습니다 — LifetimeScope 등록을 확인하세요.");
                yield break;
            }

            StartCoroutine(SpawnLoop());
        }

        private IEnumerator SpawnLoop()
        {
            while (!m_GameOver)
            {
                Spawn();
                yield return new WaitForSeconds(m_Config.RespawnDelay);
            }
        }

        private void Spawn()
        {
            List<int> emptySlots = new();
            for (int i = 0; i < m_Slots.Length; i++)
            {
                if (!m_Occupied[i])
                    emptySlots.Add(i);
            }

            if (emptySlots.Count == 0)
                return;

            int slotIndex = emptySlots[Random.Range(0, emptySlots.Count)];
            m_Occupied[slotIndex] = true;

            MyMole mole = m_Resolver.Instantiate(m_MolePrefab, m_Slots[slotIndex].position, Quaternion.identity);
            mole.Collected += _ => { m_Occupied[slotIndex] = false; };
        }

        public void StopSpawning()
        {
            m_GameOver = true;
        }
    }
}
