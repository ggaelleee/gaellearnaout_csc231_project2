using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelContinue : MonoBehaviour
{
    public void LoadLevelTwo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level02");
    }
}