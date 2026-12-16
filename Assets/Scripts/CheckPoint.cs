using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerRespawn>().ReachedChechpoint(transform.position.x, transform.position.y);
            gameObject.GetComponent<Animator>().enabled = true;
        }
    }
}
