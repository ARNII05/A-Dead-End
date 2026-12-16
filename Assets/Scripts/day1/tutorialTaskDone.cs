using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class tutorialTaskDone : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject img;
    private bool IsTrigger = false;
    public TextMeshProUGUI dialogText;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && IsTrigger)
        {
            if (PlayerPrefs.GetInt("dishesTaskDone") == 1)
            {
                SceneManager.LoadScene("taskCleanDishes");
            } else
            {
                StartCoroutine(wait());
                PlayerPrefs.SetInt("canSleep", 1);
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
        dialogText.text = "Ya he lavado los platos... Porque deberia hacerlo de nuevo?";
        yield return new WaitForSeconds(2f);
        dialogText.text = "";

    }
}
