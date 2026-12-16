using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class D2KitchenText : MonoBehaviour
{
    public TextMeshProUGUI ContinueText;
    public TextMeshProUGUI ContinueText2;
    public TextMeshProUGUI dialogText;
    public TextMeshProUGUI MainText;
    public GameObject panel;
    public GameObject MC;
    public GameObject Mom;
    public GameObject enter;
    public GameObject enter2;
    private int validator = 0;
    private bool canEnter = false;
    private string[] texts = { "(Laura entra en la cocina. Su madre está viendo la tele mientras desayuna.)",
        "Mama: ¡Buenos días, Laura! Hoy dormiste bastante, ¿eh?",
        "Sí… creo que sí.",
        "(La madre señala la tele mientras apaga el televisor.)",
        "Mama: Por cierto, acabo de ver un reportaje interesante sobre el TEA… el Trastorno del Espectro Autista. Hablan de cómo algunas personas no se dan cuenta de que lo tienen hasta mucho después.",
        "¿TEA? Nunca había oído hablar de eso.",
        "Ah, qué interesante…"
,       "(La madre se levanta y recoge su taza.)",
        "Mama: Bueno, cariño, yo me voy al salón. Recuerda que tienes cosas que hacer hoy.",
        "(Laura observa a su madre salir de la cocina.)",
        "¿Cosas que hacer? Mejor reviso la libreta para ver qué es.",
        "(Laura saca la libreta y lee lo que escribió.)",
        "Lavar los platos otra vez… Bueno, será mejor que lo haga. Aunque esta vez ya lo se hacer."

    };
    private string enterText = "...ENTER para continuar";
    public PlayerMovement playerMovement;
    private int nextDialog = 0;
    void Start()
    {
        MC.SetActive(false);
        Mom.SetActive(false);
        StartCoroutine(SlowText(texts[0], false, MainText, 0.03f, 0.4f));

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
            if (nextDialog == 0 || nextDialog == 3 || nextDialog == 7 || nextDialog == 9 || nextDialog == 11)
            {
                
                StartCoroutine(SlowText(enterText, true, ContinueText, 0.02f, 0.02f));
                canEnter = true;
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
        if (Input.GetKeyDown(KeyCode.Q))
        {

            ContinueText.text = "";
            ContinueText2.text = "";
            MainText.text = "";
            dialogText.text = "";
            StartCoroutine(SlowText(texts[nextDialog], false, dialogText, 0.03f, 0.04f));
        }
        if (Input.GetKeyDown(KeyCode.Return) && canEnter && validator == 1)
        {

            ContinueText.text = "";
            ContinueText2.text = "";
            MainText.text = "";
            dialogText.text = "";

            canEnter = false;
            if (nextDialog < texts.Length)
            {
                MC.SetActive(true);
                if (nextDialog != 9 && nextDialog < 9)
                {
                    Mom.SetActive(true);
                }
                

                panel.SetActive(false);
                if (nextDialog == 3 || nextDialog == 7 || nextDialog == 9 || nextDialog == 11)
                {
                    MC.SetActive(false);
                    Mom.SetActive(false);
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
                playerMovement.cantMove = true;
            }
        }
    }
}
