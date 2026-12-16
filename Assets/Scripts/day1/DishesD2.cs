using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DishesD2 : MonoBehaviour
{
    public GameObject img;
    private bool IsTrigger = false;
    public TextMeshProUGUI dialogText;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && IsTrigger)
        {
            StartCoroutine(wait());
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
        dialogText.text = "Ya se lavar los platos... Tal vez pueda hacerlo mas rapido. Mi libreta puede ayudarme";
        yield return new WaitForSeconds(2f);
        dialogText.text = "";

    }
}
