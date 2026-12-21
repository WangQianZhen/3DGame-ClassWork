using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class GameFlowController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private string titleScene = "TitleScene";

    private bool manuallyPaused;

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = GameManager.Instance;
        }

        if (gameManager == null || pausePanel == null || levelUpPanel == null)
        {
            Debug.LogError("遊戲流程缺少必要的面板或 GameManager。", this);
            enabled = false;
            return;
        }

        pausePanel.SetActive(false);
        gameManager.GameOverStarted += HandleGameOver;

        if (gameManager.IsGameOver)
        {
            HandleGameOver();
        }
    }

    private void Update()
    {
        if (gameManager.IsGameOver)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (manuallyPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        if (gameManager == null || pausePanel == null || levelUpPanel == null ||
            gameManager.IsGameOver || manuallyPaused ||
            levelUpPanel.activeInHierarchy || Time.timeScale <= 0f)
        {
            return;
        }

        manuallyPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!manuallyPaused || gameManager == null || pausePanel == null ||
            levelUpPanel == null || gameManager.IsGameOver || levelUpPanel.activeInHierarchy)
        {
            return;
        }

        manuallyPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void HandleGameOver()
    {
        manuallyPaused = false;
        pausePanel.SetActive(false);
    }

    public void Restart()
    {
        if (gameManager == null || (!gameManager.IsGameOver && !manuallyPaused))
        {
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToTitle()
    {
        if (!Application.CanStreamedLevelBeLoaded(titleScene))
        {
            Debug.LogError("請確認標題場景已納入 Build Profiles。", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(titleScene);
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.GameOverStarted -= HandleGameOver;
        }
    }
}
