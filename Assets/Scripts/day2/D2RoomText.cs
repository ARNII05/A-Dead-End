using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class D2RoomText : MonoBehaviour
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
    private string[] texts = {"(Laura está acostada en la cama, mirando su libreta y el techo.)",
        "El estudio del que habló mamá… Quizá sea interesante. Podría leer un poco sobre eso.",
        "(Laura toma su móvil o una revista que estaba en su escritorio y comienza a buscar información sobre el TEA.)",
            "Es curioso… Algunas cosas de las que dicen me resultan familiares, pero seguro que no tiene nada que ver conmigo.",
            "(Laura bosteza y deja el móvil o la revista a un lado, apagando la luz.)",
            "Supongo que no tiene sentido pensar demasiado en esto. Mejor descanso…",
            "(Se queda dormida, y la escena termina en silencio, dejando la sensación de que algo no encaja del todo.)"

    };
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
            if (nextDialog == 0 || nextDialog == 2 || nextDialog == 4 || nextDialog == 6)
            {
                // TODO: hacer que la madre desaparezca aqui
                StartCoroutine(SlowText(enterText, true, ContinueText, 0.02f, 0.02f));
                canEnter = true;
            }
            else if (nextDialog == 9)
            {
                canEnter = false;
            }
            else
            {
                enter2.SetActive(true);
                StartCoroutine(SlowText(enterText, true, ContinueText2, 0.02f, 0.02f));
                canEnter = true;
            }

            nextDialog++;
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

            canEnter = false;
            if (nextDialog < texts.Length)
            {
                

                panel.SetActive(false);
                if (nextDialog == 2 || nextDialog == 4 || nextDialog == 6)
                {
                    panel.SetActive(true);
                    StartCoroutine(SlowText(texts[nextDialog], false, MainText, 0.03f, 0.04f));
                }
                else
                {
                    StartCoroutine(SlowText(texts[nextDialog], false, dialogText, 0.03f, 0.04f));
                }

            }
            else
            {
                SceneManager.LoadScene("D3WakeUp");
            }
        }
    }
}

