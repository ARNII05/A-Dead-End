using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitByPlayer : MonoBehaviour
{
    public Animator animator;

    public GameObject enemy;

    public Rigidbody2D rb;
    public bool touch = true;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && touch)
        {
            transform.position = transform.position;
            transform.rotation = Quaternion.Euler(0, 0, 0); 
            animator.Play("hit");
            Destroy(enemy);
            animator.SetBool("run", true);
            touch = false;
            Invoke(nameof(SetBool),1);  
        }
    }

    private void SetBool()
    {
        touch = true;
    }
}
