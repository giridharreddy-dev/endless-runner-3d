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

    void OnDestroy()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
        }
    }

    void Update()
    {
        if (SceneTransition.IsTransitioning)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (SceneTransition.IsTransitioning || (player != null && player.HasEnded))
        {
            return;
        }
        SetPaused(!isPaused);
    }

    public void Pause()
    {
        if (SceneTransition.IsTransitioning || (player != null && player.HasEnded))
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
        if (SceneTransition.IsTransitioning)
        {
            return;
        }
        isPaused = false;
        SoundManager.PlayResource("Audio/click");
        SceneTransition.Load("Menu", 0.10f, delegate
        {
            Time.timeScale = 1f;
        });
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
