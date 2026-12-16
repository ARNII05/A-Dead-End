using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public static Rigidbody2D rb;
    public float Speed = 4f;
    public float JumpSpeed = 10f;
    public static Vector2 defaultPos = new(-0.454f, -0.476f);
    public static int lives = 3;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public bool cantMove = false;

    void Start()
    {
        Application.targetFrameRate = 60;
        rb = GetComponent<Rigidbody2D>();
        //SceneManager.LoadScene(sceneToLoad);
    }

    void FixedUpdate()
    {
        if (cantMove)
        {
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                rb.velocity = new Vector2(Speed, rb.velocity.y);
                spriteRenderer.flipX = true;
                animator.SetBool("idle", false);
                animator.SetBool("walk", true);
            }
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                rb.velocity = new Vector2(-Speed, rb.velocity.y);
                spriteRenderer.flipX = false;
                animator.SetBool("idle", false);
                animator.SetBool("walk",true);
            }
            else
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
                animator.SetBool("idle", true);
                animator.SetBool("walk", false); 
            }
        }
    }
}