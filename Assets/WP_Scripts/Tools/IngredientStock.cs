using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class IngredientStock
{
    public Ingredient ingredient;
    [SerializeField] int startStockAmount;
    [HideInInspector] public int currentStockAmount;

    public UnityEvent<int> onChangeStockAmount;

    public void SetAmount()
    {
        currentStockAmount = startStockAmount;
        onChangeStockAmount.Invoke(currentStockAmount);
    }
    public void ChangeStockAmount(int amount)
    {
        currentStockAmount += amount;
        onChangeStockAmount.Invoke(currentStockAmount);
    }

    public void RefreshUI()
    {
        onChangeStockAmount.Invoke(currentStockAmount);
    }

}
