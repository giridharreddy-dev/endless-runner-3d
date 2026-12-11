using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    public void play()
    {
        Time.timeScale = 1f;
        SoundManager.PlayResource("Audio/click");
        SceneTransition.Load("1", 0.10f);
    }

    public void Right()
    {
        if (transform.position.x == 0 || transform.position.x == -2)//if getkey then it will run continous to run once getkeydown
        {
            transform.position = new Vector3(transform.position.x + 2, 0, 0);
        }
        if (transform.position.x == 0 || transform.position.x == 2)//if getkey then it will run continous to run once getkeydown
        {
            transform.position = new Vector3(transform.position.x + 2, 0, 0);
        }
    }

    public void Menu()
    {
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
