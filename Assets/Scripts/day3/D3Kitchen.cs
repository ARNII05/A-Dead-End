using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class D3Kitchen : MonoBehaviour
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
    private string[] texts = {
        "(Laura entra en la cocina. Su madre está preparando el desayuno, como siempre. La escena se siente familiar, pero Laura está decidida a hablar.)",
        "Mama: Buenos días, Laura. ¿Dormiste bien?",
        "Más o menos… Mamá, ¿puedo decirte algo?",
        "Mama: Claro, cariño. ¿Qué pasa?",
        "Es que… creo que no estoy bien. El artículo del que hablaste ayer… me hizo pensar. Hay cosas que siento, cosas que no entiendo, y… no soy feliz. Siento que algo en mí está roto, pero no sé qué es.",
        "(La madre deja lo que estaba haciendo, se acerca y le pone una mano en el hombro.)",
        "Mama: Laura, cariño, no estás rota. Nadie lo está. A veces, simplemente necesitamos un poco de ayuda para entendernos mejor. Y si sientes que no te entiendes, iremos juntos a alguien que pueda ayudarte.",
        "¿De verdad? ¿Crees que alguien me puede ayudar?",
        "Mama: Por supuesto. Nadie tiene que enfrentarse a todo esto sola. Vamos a encontrar respuestas juntas, ¿vale?",
        "Quizá mamá tiene razón. Tal vez… pueda entenderme algún día.",
        "Algunas respuestas tardan en llegar. Pero lo importante es tener a alguien que crea en ti y te acompañe en el camino.",
            "Laura no está sola. Y ahora, su viaje para comprenderse a sí misma acaba de empezar."
    };
    private string enterText = "...ENTER para continuar";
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
            if (nextDialog == 0 || nextDialog == 5 || nextDialog == 10 || nextDialog == 11)
            {
                // TODO: hacer que la madre desaparezca aqui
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
                Mom.SetActive(true);
                

                panel.SetActive(false);
                if (nextDialog == 5 || nextDialog == 10 || nextDialog == 11)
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
                Music.instance.gameObject.SetActive(false);
                SceneManager.LoadScene("Credits");
            }
        }
    }
}