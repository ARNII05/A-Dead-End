using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<string> inventory = new();

    public void AddToInventory(string Item)
    {
        inventory.Add(Item);
    }
}