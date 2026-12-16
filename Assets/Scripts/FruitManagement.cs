using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class FruitManagement : MonoBehaviour
{
    public Text AllCollected;
    public GameObject transition;
    public static string[] CheckedIndex = new string[3];
    private string[] AllFruits = { "Bananas", "Orange", "Pineapple" };
    int TotalFruits;

    public TextMeshProUGUI FruitText;

    public void Start()
    {
        PlayerPrefs.SetInt($"Scene{SceneManager.GetActiveScene().name}", 0);
        TotalFruits=transform.childCount;
        FruitCounter(0);
    }

    public void Update()
    {
        FruitCounts();
    }

    public void FruitCounts()
    {
        if (transform.childCount==0)
        {
            SavedLevel();
            AllCollected.gameObject.SetActive(true);
            transition.transform.gameObject.SetActive(true);
            Invoke(nameof(ChangeScene), 1);
        }
    }

    public void FruitCounter(int count)
    {
        FruitText.text = $"{count}/{TotalFruits}";
    }

    public void ChangeScene()
    {
       SceneManager.LoadScene("MainMenu");
    }

    public void SavedLevel()
    {
        PlayerPrefs.SetInt($"Scene{SceneManager.GetActiveScene().buildIndex}",1);
    }
}