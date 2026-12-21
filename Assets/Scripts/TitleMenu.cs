using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class TitleMenu : MonoBehaviour
{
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
