using System;
using UnityEngine;

public class ClientScript : MonoBehaviour
{
    Client clientDataSO;

    public static Action ClientCured;
    public static Action ClientFailed;
    public static Action ClientHalfCured;

    //Function which checks potion after giveing it to the client!
    public void CureCheck(Potion potion)
    {
        bool alergicReaction = false;

        bool fatalMistake = false;
        bool allSymptomesCured = true;

        int clientSymptomsCuredNum = clientDataSO.clientSymptoms.Length; 

        //Checking for all symptomes, are they cured by potion ingredients
        foreach(var symptom in clientDataSO.clientSymptoms)
        {
            if(!IngredientCheck(symptom, potion))
            {
                allSymptomesCured = false;
                //This number is needed to know how many symptoms are cured.
                clientSymptomsCuredNum--;
                if (symptom.fatalSymptom = true)
                {
                    fatalMistake = true;
                }
            }
        }
    }

    //Function checks are ingredien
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
    //To do!!!
    bool AlergiesCheck()
    {
        return false;
    }
}
