using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WalkInLoop : MonoBehaviour
{
    public float Speed = 4f;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

    private float timer = 0f; 
    public bool movingLeft = true;

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 3f)
        {
            movingLeft = !movingLeft;
            timer = 0f;
        }

        if (movingLeft)
        {
            rb.velocity = new Vector2(-Speed, rb.velocity.y);
            spriteRenderer.flipX = false;
        }
        else
        {
            rb.velocity = new Vector2(Speed, rb.velocity.y);
            spriteRenderer.flipX = true;
        }
    }
}
