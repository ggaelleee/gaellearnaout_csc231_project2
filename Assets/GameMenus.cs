using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameMenus : MonoBehaviour
{
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject winMessage;
    [SerializeField] private GameObject gameOverPanel;

    private void Start()
    {
        bool showTitle = gameObject.scene.name == "Level01";

        titlePanel.SetActive(showTitle);
        pausePanel.SetActive(false);
        Time.timeScale = showTitle ? 0f : 1f;
    }

    private void Update()
    {
        if (titlePanel.activeSelf || winMessage.activeInHierarchy || gameOverPanel.activeInHierarchy)
            return;

        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            bool pause = !pausePanel.activeSelf;
            pausePanel.SetActive(pause);
            Time.timeScale = pause ? 0f : 1f;
        }
    }

    public void PlayGame()
    {
        titlePanel.SetActive(false);
        Resume();
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}