using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EditLives : MonoBehaviour
{
    private int actualLives=3;

    public GameObject[] Hearts = new GameObject[3];

    public HitByPlayer ht;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") && ht.touch)
        {
            EditHearts();
            transform.GetComponent<PlayerRespawn>().PlayerDamaged();
        }
    }

    public void ShowHearts()
    {
        for (int i=0; i < actualLives; i++)
        {
            Hearts[i].SetActive(true);
        }
    }

    public void EditHearts()
    {
        Hearts[actualLives-1].SetActive(false);
        actualLives--;

        if (actualLives == 0)
        {
            FinishLevel();
        }
    }

    public void FinishLevel()
    {
        SceneManager.LoadScene("MainMenu");
    }
}