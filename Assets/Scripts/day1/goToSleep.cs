using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class goToSleep : MonoBehaviour
{
    public GameObject img;
    private bool IsTrigger = false;
    public TextMeshProUGUI dialogText;
    public string nextDay = "";
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && IsTrigger)
        {
            if (PlayerPrefs.GetInt("canSleep") == 1)
            {
                SceneManager.LoadScene(nextDay);

            }
            else
            {
                StartCoroutine(wait());
            }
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

    public IEnumerator wait()
    {
        dialogText.text = "Aun no es la hora de dormir. Me suena que me quedan cosas que hacer, deberia revisar la libreta?";
        yield return new WaitForSeconds(2f);
        dialogText.text = "";

    }
}
