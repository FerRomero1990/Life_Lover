using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class InventoryAnimals : MonoBehaviour
{
    Dictionary<string, int> animalBag = new Dictionary<string, int>()
    {
        {"Woodlice", 0}
    };

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Woodlice"))
        {
            // Desglosar
            int amountAnimals = animalBag["Woodlice"]++;
            Debug.Log(amountAnimals);
        }
    }

    public void AddAnimal(string animal, int amount)
    {
        if (animalBag.ContainsKey(animal))
        {
            animalBag[animal] += amount;
        }
    }

}
            //int amountAnimals = animalBag["Woodlice"]++;
           //Debug.Log(amountAnimals);