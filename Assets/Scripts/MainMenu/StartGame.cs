using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    private void OnMouseDown()
    {
        PlayerPrefs.SetInt("canSleep", 0);
        PlayerPrefs.SetInt("dishesTaskDone", 1);
        SceneManager.LoadScene("StarterText");
    }
}
