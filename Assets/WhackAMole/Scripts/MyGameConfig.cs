using System;
using UnityEngine;

namespace DIStudy.MoleClicker.Student
{
    [Serializable]
    public class MyGameConfig
    {
        [SerializeField]
        private int m_MoleValue = 1;

        [SerializeField]
        private float m_AutoSaveInterval = 10f;

        [SerializeField]
        private int m_MoleCount = 1;

        [SerializeField]
        private float m_RespawnDelay = 0.2f;

         [SerializeField]
         private float m_MoleLifeTime = 0.1f;

         [SerializeField]
         private float m_GameTime = 30f;

        public int MoleValue => m_MoleValue;
        public float AutoSaveInterval => m_AutoSaveInterval;
        public int MoleCount => m_MoleCount;
        public float RespawnDelay => m_RespawnDelay;

        public float MoleLifeTime => m_MoleLifeTime;

        public float GameTime => m_GameTime;
    }
}
