using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HabilityMCMoviment : MonoBehaviour
{
    public PlayerMovement playerMovement;
    void Start()
    {
        playerMovement.cantMove = true;
    }
    
}
