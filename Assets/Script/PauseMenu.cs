using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Player player;

    private bool isPaused;

    void Start()
    {
        if (pausePanel == null)
        {
            Transform panelTransform = transform.Find("PausePanel");
            if (panelTransform != null)
            {
                pausePanel = panelTransform.gameObject;
            }
        }
        if (player == null)
        {
            player = FindObjectOfType<Player>();
        }
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (player != null && player.HasEnded)
        {
            return;
        }
        SetPaused(!isPaused);
    }

    public void Pause()
    {
        if (player != null && player.HasEnded)
        {
            return;
        }
        SetPaused(true);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void GoToMenu()
    {
        isPaused = false;
        SoundManager.PlayResource("Audio/click");
        SceneTransition.Load("Menu", 0.10f);
    }

    private void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(paused);
        }
        SoundManager.PlayResource("Audio/click");
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
