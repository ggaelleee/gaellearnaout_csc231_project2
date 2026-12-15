using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private GameObject winMessage;
    [SerializeField] private string nextSceneOnEnter;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerMovement>(out var player))
            return;

        if (!string.IsNullOrWhiteSpace(nextSceneOnEnter))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneOnEnter);
            return;
        }

        player.enabled = false;
        other.attachedRigidbody.simulated = false;
        winMessage.SetActive(true);
        GetComponent<BoxCollider2D>().enabled = false;
    }

    public void ContinueToLevel03()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level03");
    }
}