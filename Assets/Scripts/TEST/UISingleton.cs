using UnityEngine;
using TMPro;
using UnityEngine.UI;
using VContainer;
using UnityEngine.SceneManagement;

public class UISingleton : MonoBehaviour
{
   public TMP_Text m_InfoText;

   public Button m_AddButton;

   public Button m_SceneButton;

   public string m_TargetSceneName;

   private GlobalCounterService m_Counter;

   [Inject]
   public void Constuct(GlobalCounterService counter)
    {
        m_Counter = counter;
    }

    public void Start()
    {
        m_InfoText.text = $"{m_Counter.Id} : {m_Counter.Count}";

        m_AddButton.onClick.AddListener(OnClickAdd);
        m_SceneButton.onClick.AddListener(OnclickedScene);
    }
   public void OnClickAdd()
    {
        m_Counter.Add(1);
        m_InfoText.text = $"{m_Counter.Id} : {m_Counter.Count}";
    }

    public void OnclickedScene()
    {
        SceneManager.LoadScene(m_TargetSceneName);
    }

    
}
