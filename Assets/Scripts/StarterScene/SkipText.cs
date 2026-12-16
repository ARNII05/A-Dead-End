using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Threading;

public class SkipText : MonoBehaviour
{

    public TextMeshProUGUI MainText;
    public TextMeshProUGUI ContinueText;
    private string[] AllTexts = { "\"Esta es la historia de Laura, una niña que vive con sus padres en una pequeña casa junto al bosque. Laura es una niña especial, pero aún no lo sabe.\"",
                                 "\"Últimamente, siente algo en su interior que no puede contar, como un misterio que espera ser resuelto. Ésta es su historia, un viaje para entenderse a sí misma, día tras día...\"",
                                 };
    private string enterText = "...ENTER para continuar";
    public GameObject enter;
    private bool canEnter = false;
    private bool canExit = false;
    private int validator = 0;
    private void Start()
    {
        StartCoroutine(SlowText(AllTexts[0],false, MainText, 0.03f, 0.4f));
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
            StartCoroutine(SlowText(enterText, true, ContinueText, 0.02f, 0.02f));
            canEnter = true;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && canEnter && validator == 1)
        {
            ContinueText.text = "";
            MainText.text = "";
            if (!canExit)
            {
                canExit = true;
                canEnter = false;
                StartCoroutine(SlowText(AllTexts[1], false, MainText, 0.03f, 0.04f));
            } else
            {
                SceneManager.LoadScene("SleepIntro");
            }
        }
    }
}
