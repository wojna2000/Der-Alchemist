using System;
using UnityEngine;

public class ClientScript : MonoBehaviour
{
    Client clientDataSO;

    public static Action ClientCured;
    public static Action ClientFailed;
    public static Action ClientHalfCured;

    public enum ReasonsOfCureFails
    {
        WrongIngredient = 1,
        Poison = 2,
        AcuteAllergy = 3
    }
    public enum ResonsOfHalfedCure
    {
        SoftAllergy = 1,
        NotAllSympthomes = 2,
        WrongIngredient = 3
    }

    public void CureCheck(Potion potion)
    {
        bool allergicForLiquidBase = false;
        bool allergicForIngredient = false;

        bool fatalMistake = false;
        bool allSymptomesCured = true;

        //Checking for all symptomes, are they cured by potion ingredients
        foreach(var symptom in clientDataSO.clientSymptoms)
        {
            if(!IngredientCheck(symptom, potion))
            {
                allSymptomesCured = false;
                if (symptom.fatalSymptom = true)
                {
                    fatalMistake = true;
                }
            }
        }
    }


    bool IngredientCheck(Symptom symptomToCheck, Potion potion)
    {
        foreach(var ingridient in symptomToCheck.remedyIngredients)
        {
            if(ingridient == potion.firstIngredient.ingredientName || ingridient == potion.secondIngredient.ingredientName)
            {
                return true;
            }
        }
        return false;
    }
}
