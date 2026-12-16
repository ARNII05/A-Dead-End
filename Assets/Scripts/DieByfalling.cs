using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DieByfalling : MonoBehaviour
{
    public EditLives et;
    public PlayerRespawn pr;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            et.EditHearts();
            pr.RestartPosition();
        }
    }
}
