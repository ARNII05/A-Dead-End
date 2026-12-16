using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.EventSystems.EventTrigger;
using static UnityEngine.Rendering.DebugUI;

public class TextSceneRoom : MonoBehaviour
{
    public TextMeshProUGUI ContinueText;
    public TextMeshProUGUI dialogText;
    public GameObject enter;
    private bool canEnter = false;
    private string[] texts = { "Bah, da igual. Será mejor que baje. Mamá estará en la cocina." };
    private string enterText = "...ENTER para continuar";
    public PlayerMovement playerMovement;
    void Start()
    {
        StartCoroutine(SlowText(texts[0], false, dialogText, 0.03f, 0.4f));
    }

    public IEnumerator SlowText(string text, bool b, TextMeshProUGUI T, float delay, float breakDelay)
    {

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

        if (!b)
        {
            enter.SetActive(true);
            
            StartCoroutine(SlowText(enterText, true, ContinueText, 0.02f, 0.02f));
            

            canEnter = true;
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && canEnter)
        {
            ContinueText.text = "";
            dialogText.text = "";
            StartCoroutine(SlowText("(Usa A y D para moverte)", true, dialogText, 0.02f, 0.02f));
            playerMovement.cantMove = true;
            canEnter = false;
        }
    }
}
