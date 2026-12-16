using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class D2KitchenWithoutText : MonoBehaviour
{
    public PlayerMovement playerMovement;
    void Start()
    {
        playerMovement.cantMove = true;
    }

}
