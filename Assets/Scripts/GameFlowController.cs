using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class GameFlowController : MonoBehaviour
{
    private bool returning;

    // This project currently has only one scene in the build list.
    public void ReturnToGame()
    {
        if (returning) return;
        returning = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
