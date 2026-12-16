using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpongeCollision : MonoBehaviour
{
    int vida = 5;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.tag);
        if (collision.CompareTag("sponge"))
        {
            vida--;
        }


        if (vida == 0)
        {

            Destroy(gameObject);
        }
    }
}
