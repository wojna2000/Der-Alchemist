using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using System.Threading.Tasks;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Collections;

public class ClientScript : MonoBehaviour
{
    public static Client clientDataSO { get; private set; }

    public UnityEvent ClientCured;
    public UnityEvent ClientFailed;
    public UnityEvent ClientHalfCured;
    public UnityEvent ClientFatalMistake;

    public UnityEvent ClientFinished;
    public UnityEvent<int> ClientPay;

    [SerializeField] int partialCureMarginOfError = 1;

    [SerializeField] LiquidBase defaultBase;


    bool alergicReaction = false;

    bool fatalMistake = false;
    bool allSymptomesCured = true;
    bool partialCured = true;

    int clientSymptomsCuredNum;

    [SerializeField] ClientWindow clientWindow;

    [Header("Client queue setup")]
    [SerializeField] float clientDelay;
    private void Start()
    {
        StartNewClientProcedure();

        
    }

   
    private void OnEnable()
    {
        ClientManager.Instance.clientsEvents.OnNextClientData += GiveClientData;

        ClientCured.AddListener(OnClientCuredQuestCheck);
        ClientHalfCured.AddListener(OnClientHalfCuredQuestCheck);
        ClientFailed.AddListener(OnClientFailQuestCheck);
        ClientFatalMistake.AddListener(OnClientFatalQuestCheck);
    }

    private void OnDisable()
    {
        ClientManager.Instance.clientsEvents.OnNextClientData -= GiveClientData;

        ClientCured.RemoveListener(OnClientCuredQuestCheck);
        ClientHalfCured.RemoveListener(OnClientHalfCuredQuestCheck);
        ClientFailed.RemoveListener(OnClientFailQuestCheck);
        ClientFatalMistake.RemoveListener(OnClientFatalQuestCheck);
    }



    //Function which checks potion after giveing it to the client!
    public void CureCheck(Potion potion)
    {
        clientSymptomsCuredNum = clientDataSO.clientSymptoms.Length;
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
        alergicReaction = false;
        fatalMistake = false;
        allSymptomesCured = true;
        partialCured = true;

        clientSymptomsCuredNum = clientDataSO.clientSymptoms.Length;
        if (clientDataSO.clientIllnes != null || potion.liquidBase.thirdBase == true)
        {
            if (potion.liquidBase.thirdBase == true)
            {
                Debug.Log("Sprawdzam 3 bazê");
                ThirdBaseCheck(potion);
                return;
            }
            else
            {
                allSymptomesCured = false;
            }
        }

        //Checking for all symptomes, are they cured by potion ingredients
        foreach (var symptom in clientDataSO.clientSymptoms)
        {
            if (!IngredientCheck(symptom, potion))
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
        AlergiesCheck(potion);
        if (alergicReaction) Debug.Log("Wykryto Alergie!!!");

        if (!BaseCheck(potion))
        {
            alergicReaction = true;
            Debug.Log("Wykryto Alergiê z baz¹!!!");
        }
 

        if (( !allSymptomesCured && clientSymptomsCuredNum < clientDataSO.clientSymptoms.Length - partialCureMarginOfError) || clientSymptomsCuredNum <= 0)//Checks partial cured condition
        {
            partialCured = false;
        }
        if (clientDataSO.clientSymptoms.Length == 0) allSymptomesCured = true;

       
        ClientOutcome();
        
    }

    void ClientOutcome()
    {
        if (fatalMistake)
        {
            ClientFinished?.Invoke();
            ClientFatalMistake.Invoke();
        }
        else if (allSymptomesCured && !alergicReaction)
        {
            ClientFinished?.Invoke();
            ClientCured.Invoke();
            ClientPay.Invoke(clientDataSO.moneyForCure);
        }
        else if ((allSymptomesCured && alergicReaction) || partialCured)
        {
            ClientFinished?.Invoke();
            ClientHalfCured.Invoke();
            ClientPay.Invoke(clientDataSO.moneyForHalfCure);
        }
        else
        {
            ClientFinished?.Invoke();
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

    public async void GiveClientData(Client client)
    {
        if (client == null)
        {
            Debug.LogWarning("Brak danych klienta!!!");
            return;
        }
        clientDataSO = client;
        Debug.Log("New Client Data has been given.");
        //Poni¿sze funkcje s³u¿¹ jedynie do debugowania w prototypie, musz¹ zrobiæ wyjazd na póŸniejszym etapie produkcji!!!
        await Task.Delay(3000);
        PrototypeMenu.Instance.ShowText("New Client: " + clientDataSO.clientRace);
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
        if (potion.liquidBase == defaultBase) return true;
        return false;
    }

    // Test functions (Only for first prototype)
    public void DebugingPotions(string textToDebug)
    {
        Debug.Log(textToDebug);
    }

    void AlergiesCheck(Potion potion)
    {
        foreach (var allergy in clientDataSO.clientAllergies)
        {
            foreach (var allergyData in allergy.allergyData)
            {
                bool hasFirstIngredient =
                 potion.firstIngredient == allergyData.ingredientsNeeded.firstIngredient ||
                 potion.secondIngredient == allergyData.ingredientsNeeded.firstIngredient;

                bool hasSecondIngredient =
                    potion.firstIngredient == allergyData.ingredientsNeeded.secondIngredient ||
                    potion.secondIngredient == allergyData.ingredientsNeeded.secondIngredient;

                if (hasFirstIngredient && hasSecondIngredient)
                {
                    switch (allergy.antyAllergensIndex)
                    {
                        case 1:
                            if (potion.firstAntyAllergicIngredient >= allergyData.antyAllergensCount)
                            {
                                Debug.Log("Uda³o siê powstrzymaæ reakcjê alergiczn¹ na : " + allergy.allergyName);
                            }
                            else
                            {
                                Debug.Log("Nie powstrzymano alergi na: " + allergy.allergyName);
                                alergicReaction = true;
                            }
                            break;
                        case 2:
                            if (potion.secondAntyAllergicIngredient >= allergyData.antyAllergensCount)
                            {
                                Debug.Log("Uda³o siê powstrzymaæ reakcjê alergiczn¹ na : " + allergy.allergyName);
                            }
                            else
                            {
                                Debug.Log("Nie powstrzymano alergi na: " + allergy.allergyName);
                                alergicReaction = true;
                            }

                            break;
                        case 3:
                            if (potion.thirdAntyAllergicIngredient >= allergyData.antyAllergensCount)
                            {
                                Debug.Log("Uda³o siê powstrzymaæ reakcjê alergiczn¹ na: " + allergy.allergyName);
                            }
                            else
                            {
                                Debug.Log("Nie powstrzymano alergi na: " + allergy.allergyName);
                                alergicReaction = true;
                            }

                            break;
                    }

                }
            }
        }
    }

    void ThirdBaseCheck (Potion potion)
    {
        if (clientDataSO.clientIllnes == null)
        {
            allSymptomesCured = false;
            partialCured = false;
            fatalMistake = false;

            foreach (var symptom in clientDataSO.clientSymptoms)
            {
                if(symptom.fatalSymptom == true) fatalMistake = true;
                ClientOutcome();
                return;
            }
        }
        bool healed = true;
        foreach (var ingerdient in clientDataSO.clientIllnes.remedyIngredients)
        {
            if (ingerdient != potion.firstIngredient.ingredientName && ingerdient != potion.secondIngredient.ingredientName)
            {
                healed = false;
            }
        }

        if (healed)
        {
            allSymptomesCured = true;
            fatalMistake = false;
        }
        else
        {
            allSymptomesCured = false;
            if (clientDataSO.clientIllnes.ilnessFatal) fatalMistake = true;
        }
        ClientOutcome();
        
    }
    
    public void StartClientDialogue()
    {
        NarrativeManager.Instance.dialogueEventManager.EnterDialogue(clientDataSO.DialogueKnotName);
    }

    public void StartNewClientProcedure()
    {
        StartCoroutine(ClientProcedure());
    }

    IEnumerator ClientProcedure()
    {
        Debug.Log("Start ClientProcedure!");
        while (GameStatesManager.GameState != GameState.DialogueState)
        {
            yield return null;
        }
        yield return new WaitForSeconds(clientDelay);
        clientWindow.ClientSetUp(clientDataSO);
        StartClientDialogue();
    }

    private void OnClientCuredQuestCheck()
    {
        NarrativeManager.Instance.questManager.AllQuestsCheck(clientDataSO, HealStates.Cured);
    }

    private void OnClientHalfCuredQuestCheck()
    {
        NarrativeManager.Instance.questManager.AllQuestsCheck(clientDataSO, HealStates.halfCured);
    }
    private void OnClientFailQuestCheck()
    {
        NarrativeManager.Instance.questManager.AllQuestsCheck(clientDataSO, HealStates.fail);
    }

    private void OnClientFatalQuestCheck()
    {
        NarrativeManager.Instance.questManager.AllQuestsCheck(clientDataSO, HealStates.fatal);
    }
}

