using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;

public class NewBehaviourScript : MonoBehaviour
{
    public TextMeshProUGUI MainText;
    public TextMeshProUGUI ContinueText;
    public TextMeshProUGUI ContinueText2;
    public TextMeshProUGUI dialogText;
    public GameObject enter;
    public GameObject MC;
    public GameObject panel;
    public GameObject enter2;
    private bool canEnter = false;
    private int validator = 0;
    public PlayerMovement playerMovement;
    private string[] texts = {"(Laura se despierta lentamente, mirando el techo. El despertador muestra la fecha: 15 de febrero.)",
        "Qué raro… Hoy también es 15 de febrero. Pensaba que eso fue ayer…",
        "Seguro que es una tontería. Mejor bajo a la cocina antes de que mamá me llame."
    };
    private string enterText = "...ENTER para continuar";
    int nextDialog = 0;

    void Start()
    {
        MC.SetActive(false);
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
            if (nextDialog > 0)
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
                if (nextDialog > 0)
                {
                    panel.SetActive(false);
                    MC.SetActive(true);
                    StartCoroutine(SlowText(texts[nextDialog], false, dialogText, 0.03f, 0.04f));
                }
                else
                {
                    panel.SetActive(true);
                    MC.SetActive(false);
                    StartCoroutine(SlowText(texts[nextDialog], false, MainText, 0.03f, 0.04f));
                }

            }
            else
            {
                playerMovement.cantMove = true;
            }
        }
    }
}
