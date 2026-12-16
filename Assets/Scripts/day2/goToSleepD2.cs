using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class goToSleepD2 : MonoBehaviour
{
    public GameObject img;
    private bool IsTrigger = false;
    public string nextDay = "";
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && IsTrigger)
        {
            
            SceneManager.LoadScene(nextDay);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            IsTrigger = true;
            img.SetActive(true);

        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        IsTrigger = false;
        if (img != null) img.SetActive(false);
    }

}
