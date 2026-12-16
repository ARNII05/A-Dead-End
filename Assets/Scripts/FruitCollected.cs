using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FruitCollected : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //gameObject.transform.GetChild(0).gameObject.SetActive(true);
            spriteRenderer.enabled = false;
            Destroy(gameObject,0.5f);
        }
    }
}