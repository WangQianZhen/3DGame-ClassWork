using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class TitleMenu : MonoBehaviour
{
    private void Awake()
    {
        foreach (var button in GetComponentsInChildren<UnityEngine.UI.Button>(true))
            if (button.GetComponent<ButtonHoverTween>() == null)
                button.gameObject.AddComponent<ButtonHoverTween>();
    }

    [SerializeField] private string gameplayScene;

    public void StartGame()
    {
        if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            Debug.LogError("請確認遊戲場景名稱與 Build Profiles 場景清單。", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplayScene);
    }
}
