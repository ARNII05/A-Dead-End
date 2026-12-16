using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneTrigger : MonoBehaviour
{
    public string sceneToLoad;
    public TextMeshProUGUI TextMessage;
    private bool isPlayerInTrigger = false;

    public int ActualScene;

    public void Start()
    {
        CheckLevel();
        //PlayerPrefs.DeleteKey("Scene1");
    }

    void Update()
    {
        if (isPlayerInTrigger && Input.GetKeyDown(KeyCode.E) && !CheckLevel())
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = false;
        }
    }

    public bool CheckLevel()
    {
        if (!sceneToLoad.Equals("Scene1") && PlayerPrefs.GetInt($"Scene{ActualScene-1}") != 1)
        {
            TextMessage.color = Color.red;
            return true;
        }
        else
        {
            TextMessage.color = Color.white;
        }

        return false;
    }
}