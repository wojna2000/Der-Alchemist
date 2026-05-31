using UnityEngine;
using System;
[Serializable]
public class AllergyDataSet
{
    public IngredientsDuo ingredientsNeeded;

   

    [Range(1, 5)] public int antyAllergensCount;
}
