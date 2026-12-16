using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.EventSystems.EventTrigger;
using static UnityEngine.Rendering.DebugUI;
using static UnityEngine.Rendering.VolumeComponent;

public class TextSceneKitchen : MonoBehaviour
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
    private string[] texts = { "(Laura entra en la cocina. Su madre está preparando el desayuno.)",
        "Mama: Buenos días, Laura. ¿Dormiste bien?",
        "Más o menos…",
        "Mama: Bueno, ánimo, cariño. ¡Hoy será un gran día! Por cierto, recuerda que te toca lavar los platos después de comer.",
        "Lavar los platos… debería apuntarlo para no olvidarlo.",
        "(Laura saca una pequeña libreta y escribe la tarea. Luego guarda la libreta en el bolsillo.)",
        "Supongo que debería desayunar…",
        "(Laura desayuna tranquilamente)",
        "Mamá me dijo algo… ¿qué era? Será mejor que revise mi libreta para asegurarme.",
        "(Usa la tecla Q para apuntar la tarea en la libreta)",
        "Ah, es verdad… lavar los platos después de comer. Qué bien que lo apunté, porque seguro que se me habría olvidado.",
        "(Laura guarda la libreta en el bolsillo y continúa desayunando.)",
        "Mamá siempre parece tan tranquila… Me pregunto si alguna vez se siente rara como yo. Quizá sea solo cosa mía…",
        "Mama: ¿Estás bien, Laura? Pareces un poco distraída.",
        "¿Eh? Sí, sí… Estoy bien.",
        "Mama: Bueno, no te entretengas mucho. Hoy tenemos cosas que hacer.",
        "Cosas que hacer… ¿Qué cosas? Espero que mamá no me haya dicho nada más y lo haya olvidado otra vez. Será mejor que intente estar más atenta…",
        "(La madre de Laura se va de la cocina)",
        "Deberia lavar los platos..."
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
                if (nextDialog == 0 || nextDialog == 5 || nextDialog == 7 || nextDialog == 11 ||nextDialog == 17)
                {
                    // TODO: hacer que la madre desaparezca aqui
                    StartCoroutine(SlowText(enterText, true, ContinueText, 0.02f, 0.02f));
                    canEnter = true;
                }
                else if (nextDialog == 9)
                {
                    canEnter = false;
                } else 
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
                    if (nextDialog != 17 && nextDialog < 17)
                    {
                        Mom.SetActive(true);
                    }
                
                    panel.SetActive(false);
                if(nextDialog == 5 || nextDialog == 7 || nextDialog == 11 || nextDialog == 17)
                {
                    MC.SetActive(false);
                    Mom.SetActive(false);
                    panel.SetActive(true);
                    StartCoroutine(SlowText(texts[nextDialog], false, MainText, 0.03f, 0.04f));
                } else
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

