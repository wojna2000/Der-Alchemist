using System;
using UnityEngine;


[System.Serializable]
public class IngredientStock
{
    Ingredient ingredient;
    int startStockAmount;
    [HideInInspector] int currentStockAmount;
}
