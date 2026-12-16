using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ShowText : MonoBehaviour
{
    public TextMeshProUGUI MainText;
    public TextMeshProUGUI ContinueText;
    public TextMeshProUGUI ContinueText2;
    public TextMeshProUGUI dialogText;
    public GameObject enter;
    public GameObject panel;
    public GameObject enter2;
    private bool canEnter = false;
    private int validator = 0;
    private string[] texts = {"(Laura está acostada en la cama, despierta lentamente y se queda mirando al techo.)",
        "\"Otra vez… esa sensación. Hay algo raro dentro de mí, pero no sé qué es. Es como si estuviera perdida, aunque esté en mi propia habitación…\"",
                    "(Laura se levanta de la cama, suspira y se encoge de hombros.)"};
    private string enterText = "...ENTER para continuar";
    int nextDialog = 0;

    void Start()
    {
        StartCoroutine(SlowText(texts[nextDialog], false, MainText, 0.03f, 0.4f));
    }

    public IEnumerator SlowText(string text, bool b, TextMeshProUGUI T, float delay, float breakDelay)
    {
        validator = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n' || text[i] == '.')
            {
                T.text += text[i];
                yield return new WaitForSeconds(breakDelay);
            }
            else if (text[i] == ',')
            {
                T.text += text[i];
                yield return new WaitForSeconds(0.2f);
            }
            else
            {
                T.text += text[i];
                yield return new WaitForSeconds(delay);
            }
        }

        validator = 1;

        if (!b)
        {
            enter.SetActive(true);
            if (nextDialog == 1)
            {
                enter2.SetActive(true);
                StartCoroutine(SlowText(enterText, true, ContinueText2, 0.02f, 0.02f));
            }
            else
            {
                StartCoroutine(SlowText(enterText, true, ContinueText, 0.02f, 0.02f));
            }

            nextDialog++;

            canEnter = true;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && canEnter && validator == 1)
        {
            ContinueText.text = "";
            ContinueText2.text = "";
            MainText.text = "";
            dialogText.text = "";
            if (nextDialog < texts.Length)
            {
                canEnter = false;
                if(nextDialog == 1)
                {
                    panel.SetActive(false);
                    StartCoroutine(SlowText(texts[nextDialog], false, dialogText, 0.03f, 0.04f));
                } else
                {
                    panel.SetActive(true);
                    StartCoroutine(SlowText(texts[nextDialog], false, MainText, 0.03f, 0.04f));
                }
                
            }
            else
            {
                SceneManager.LoadScene("D1RoomText1");
            }
        }
    }
}