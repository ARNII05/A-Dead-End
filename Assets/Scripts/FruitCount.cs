using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class FruitCount : MonoBehaviour
{
    public FruitManagement fm;

    int count = 0;

    bool touch=true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Star"))
        {
            if (touch)
            {
                count++;
                fm.FruitCounter(count);
                touch = false;
                Invoke(nameof(PutOnTrue), 0.5f);
            }
        }
    }

    private void PutOnTrue()
    {
        touch = true;
    }
}
