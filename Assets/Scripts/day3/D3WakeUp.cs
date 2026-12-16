using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class D3WakeUp : MonoBehaviour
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
    private string[] texts = { "(Laura se despierta lentamente. Mira el techo, pensativa. El despertador sigue marcando el 15 de febrero.)",
        "El artículo que mencionó mamá ayer… Describe muchas de las cosas que siento. Tal vez debería darle las gracias por enseñármelo.",
        "(Laura se  se pone los zapatos y respira profundamente.)",
        "Hoy tengo que decírselo. No entiendo por qué me siento así, pero creo que mamá me puede ayudar."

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
            if (nextDialog == 1 || nextDialog == 3)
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
                if (nextDialog == 2)
                {
                    panel.SetActive(true);
                    MC.SetActive(false);
                    StartCoroutine(SlowText(texts[nextDialog], false, MainText, 0.03f, 0.04f));
                }
                else
                {
                    panel.SetActive(false);
                    MC.SetActive(true);
                    StartCoroutine(SlowText(texts[nextDialog], false, dialogText, 0.03f, 0.04f));
                }

            }
            else
            {
                playerMovement.cantMove = true;
            }
        }
    }
}

