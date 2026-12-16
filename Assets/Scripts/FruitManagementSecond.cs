using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FruitManagementSecond : MonoBehaviour
{
    public Text AllCollected;
    public GameObject transition;
    public static string[] CheckedIndex = new string[3];
    private string[] AllFruits = { "Bananas", "Orange", "Pineapple" };
  
    public void Update()
    {
        FruitCounts();
    }

    public void FruitCounts()
    {
        if (transform.childCount==0)
        {
            AllCollected.gameObject.SetActive(true);
            transition.transform.gameObject.SetActive(true);
            Invoke("ChangeScene", 1);
        }
    }

    public void ChangeScene()
    {
       SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);   
    }
}