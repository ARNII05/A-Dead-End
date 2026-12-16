using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject OptionsPanel;

    public void Resume()
    {
        Time.timeScale = 1.0f;
        OptionsPanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
