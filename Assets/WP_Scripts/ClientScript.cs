using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class ClientScript : MonoBehaviour
{
    [SerializeField] Client clientDataSO;

    public UnityEvent ClientCured;
    public UnityEvent ClientFailed;
    public UnityEvent ClientHalfCured;
    public UnityEvent ClientFatalMistake;

    [SerializeField] int partialCureMarginOfError = 1;

    private void OnEnable()
    {
        ClientManager.Instance.clientsEvents.OnNextClientData += GiveClientData;
    }

    private void OnDisable()
    {
        ClientManager.Instance.clientsEvents.OnNextClientData -= GiveClientData;
    }



    //Function which checks potion after giveing it to the client!
    public void CureCheck(Potion potion)
    {
        Debug.Log("CureCheck began");
        if (clientDataSO == null)
        {
            Debug.LogError("ClientScript: clientDataSO is null. Call GiveClientData() before CureCheck().");
            return;
        }
        if (clientDataSO.clientSymptoms == null)
        {
            Debug.LogError("ClientScript: clientSymptoms is null in Client SO.");
            return;
        }

        bool alergicReaction = false;

        bool fatalMistake = false;
        bool allSymptomesCured = true;
        bool partialCured = true;

        int clientSymptomsCuredNum = clientDataSO.clientSymptoms.Length; 

        //Checking for all symptomes, are they cured by potion ingredients
        foreach(var symptom in clientDataSO.clientSymptoms)
        {
            if(!IngredientCheck(symptom, potion))
            {
                allSymptomesCured = false;
                //This number is needed to know how many symptoms are cured.
                clientSymptomsCuredNum--;
                if (symptom.fatalSymptom)
                {
                    fatalMistake = true;
                }
                
            }
        }
        //checking alergies
        foreach (var alergic in clientDataSO.allergyForIngredients)
        {
            if (potion.firstIngredient == alergic) alergicReaction = true;
            if (potion.secondIngredient == alergic) alergicReaction = true;
        }
        if (!BaseCheck(potion))
        {
            alergicReaction = true;
            Debug.Log("Wykryto Alergiê z baz¹!!!");
        }
        if (( !allSymptomesCured && clientSymptomsCuredNum < clientDataSO.clientSymptoms.Length - partialCureMarginOfError) || clientSymptomsCuredNum <= 0)//Checks partial cured condition
        {
            partialCured = false;
        }

        if (fatalMistake)
        {
            ClientFatalMistake.Invoke();
        }
        else if (allSymptomesCured && !alergicReaction)
        {
            ClientCured.Invoke();
        }
        else if((allSymptomesCured && alergicReaction) || partialCured )
        {
            ClientHalfCured.Invoke();
        }
        else
        {
            ClientFailed.Invoke();
        }
        ClientManager.Instance.clientsEvents.ClientFinished();
    }

    //Function checks are ingredient cureing symptoms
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

    public void GiveClientData(Client client)
    {
        clientDataSO = client;
        Debug.Log("New Client Data has been given.");
    }

    private bool BaseCheck(Potion potion)
    {
        foreach(var race in potion.liquidBase.goodForRaces)
        {
            if (race == clientDataSO.clientRace)
            {
                return true;
            }
        }
        return false;
    }

    // Test functions (Only for first prototype)
    public void DebugingPotions(string textToDebug)
    {
        Debug.Log(textToDebug);
    }

    
    public void StartClientDialogue()
    {
        NarrativeManager.Instance.dialogueEventManager.EnterDialogue(clientDataSO.DialogueKnotName);
    }
}
