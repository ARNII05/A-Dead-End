using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGame : MonoBehaviour
{
    public GameObject img;
    private bool IsTrigger = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && IsTrigger)
        {
           SceneManager.LoadScene("taskCleanDishes");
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

    //private void SwapRoom()
    //{
        
    //}
}
