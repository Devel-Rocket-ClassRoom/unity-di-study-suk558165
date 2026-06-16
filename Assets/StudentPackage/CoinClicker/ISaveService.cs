using System;

namespace DIStudy.CoinClicker.Student // 세이브용 인터페이스 
{
    public interface ISaveService
    {
        event Action<int> Saved;

        int LoadScore(); //점수 로드

        void SaveScore(int score); // 점수 기록 
    }
}
