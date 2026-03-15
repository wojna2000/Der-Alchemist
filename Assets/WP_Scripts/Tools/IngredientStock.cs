using System;
using UnityEngine;


[Serializable]
public class IngredientStock
{
    Ingredient ingredient;
    int startStockAmount;
    [HideInInspector] int currentStockAmount;
}
