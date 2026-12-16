using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextSceneKitchen2 : MonoBehaviour
{

    private string[] texts = { "Mamá siempre parece tan tranquila… Me pregunto si alguna vez se siente rara como yo. Quizá sea solo cosa mía…",

    };
    public PlayerMovement playerMovement;
    void Start()
    {
        playerMovement.cantMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
