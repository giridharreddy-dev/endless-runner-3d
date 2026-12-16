using UnityEngine;

public class Button : MonoBehaviour
{
    public void play()
    {
        if (SceneTransition.IsTransitioning)
        {
            return;
        }
        Time.timeScale = 1f;
        SoundManager.PlayResource("Audio/click");
        SceneTransition.Load("1", 0.10f);
    }

    public void Right()
    {
        float nextX = Mathf.Clamp(Mathf.Round(transform.position.x / 2f) * 2f + 2f, -2f, 2f);
        if (!Mathf.Approximately(nextX, transform.position.x))
        {
            Vector3 pos = transform.position;
            pos.x = nextX;
            transform.position = pos;
        }
    }

    public void Menu()
    {
        if (SceneTransition.IsTransitioning)
        {
            return;
        }
        Time.timeScale = 1f;
        SoundManager.PlayResource("Audio/click");
        SceneTransition.Load("Menu", 0.10f);
    }

    public void Quit()
    {
        SoundManager.PlayResource("Audio/click");
        Application.Quit();
    }
}
