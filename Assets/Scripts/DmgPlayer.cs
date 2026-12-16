using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DmgPlayer : MonoBehaviour
{
    bool DoDmg = true;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (DoDmg)
            {
                //playerAnimator.SetBool("Jump", false);
                collision.transform.GetComponent<PlayerRespawn>().PlayerDamaged();
                collision.transform.GetComponent<EditLives>().EditHearts();
                DoDmg = false;
                Invoke(nameof(PuToTrue),1);
            }
        }
    }

    void PuToTrue()
    {
        DoDmg = true;
    }
}