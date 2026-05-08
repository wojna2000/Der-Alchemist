using System;
using UnityEngine;


[System.Serializable]
public class IngredientStock
{
    public Ingredient ingredient;
    [SerializeField] int startStockAmount;
    [HideInInspector] public int currentStockAmount;


    void Start()
    {
        currentStockAmount = startStockAmount;
    }
    public void ChangeStockAmount(int amount)
    {
        currentStockAmount += amount;
    }

}
