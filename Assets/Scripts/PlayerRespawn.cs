using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawn : MonoBehaviour
{
    public Animator animator;
    public GameObject player;
    public void Start()
    {
        RestartPosition();
    }

    public void ReachedChechpoint(float x, float y)
    {
        PlayerPrefs.SetFloat("checkPointPositionX",x);
        PlayerPrefs.SetFloat("checkPointPositionY", y);
    }

    public void PlayerDamaged()
    {
        //animator.Play("hit");
        RestartPosition();
    }

    public void RestartPosition()
    {
        if (PlayerPrefs.GetFloat("checkPointPositionX") != 0 && SceneManager.GetActiveScene().buildIndex!=0)
        {
            transform.position = new Vector2(PlayerPrefs.GetFloat("checkPointPositionX"), PlayerPrefs.GetFloat("checkPointPositionY"));
            //player.GetComponent<Animator>().SetBool("Static",true);
        }
    }
}
