using UnityEngine;
using TMPro;
using Ink.Runtime;
using System.Collections;

public class DialogueUiManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dialogueTXTWindow;

    [Header("Ink StetUp")]
    [SerializeField] private TextAsset inkJson;

    private string activeNPCKnot;

    public static Story story;

   
    private bool proceedingDialogue = false;
    private bool proceedingClient = false;

    private void Awake()
    {
        story = new Story(inkJson.text);
    }
    private void Start()
    {
        BindINKAcrtions();
    }
    private void OnEnable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnEnterDialogue += EnterDialogue;

        NarrativeManager.Instance.dialogueEventManager.OnChoiceMade += ChoiceInDialogue;

        ClientManager.Instance.clientsEvents.OnClientFinished += ClientEnded;


    }

    private void OnDisable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnEnterDialogue -= EnterDialogue;

        NarrativeManager.Instance.dialogueEventManager.OnChoiceMade -= ChoiceInDialogue;

        ClientManager.Instance.clientsEvents.OnClientFinished -= ClientEnded;


    }
    private void EnterDialogue(string knotName)
    {
        if (proceedingDialogue)
        {
         ContinueOrEndStory();
            return;
        }
        activeNPCKnot = knotName;
        NarrativeManager.Instance.UnityToInk(activeNPCKnot);
        GameStatesManager.gameState = GameState.DialogueState;
        proceedingClient = true;
        proceedingDialogue = true;

        Debug.Log("Started proceeding dialogue - knotName: " +  knotName);

        if(!knotName.Equals(""))
        {
            story.ChoosePathString(knotName);
        }
        else
        {
            Debug.LogError("Knot Name is empty!!!");
        }

        ContinueOrEndStory();
    }

    public void ContinueOrEndStory()
    {
        if (!proceedingDialogue) return;
        if (story.canContinue)
        {
            dialogueTXTWindow.text = story.Continue();
        }
        else if(story.currentChoices.Count > 0)
        {
            Choice[] choices = new Choice[story.currentChoices.Count];
            for(int i  = 0; i < choices.Length; i++)
            {
                choices[i] = story.currentChoices[i];
            }

            NarrativeManager.Instance.dialogueEventManager.ChoiceDialogue(choices);
        }
        if(story.canContinue == false && story.currentChoices.Count <= 0)
        {
            GameStatesManager.gameState = GameState.PotionMaking;
            StartCoroutine(WaitForPotionGive());
        }
    }

    private void ChoiceInDialogue(int choiceIndex)
    {
        story.ChooseChoiceIndex(choiceIndex);
        ContinueOrEndStory();
    }
    private IEnumerator WaitForPotionGive()
    {
        NarrativeManager.Instance.InkToUnity(activeNPCKnot);
        while (proceedingClient) yield return null;
        EndDialogue();
    }
    public void EndDialogue()
    {  
        story.ResetState();
        proceedingDialogue = false;
        dialogueTXTWindow.text = "";
    }

    public void ClientEnded()
    {
        proceedingClient = false;
    }

    private void BindINKAcrtions()
    {
        story.BindExternalFunction("StartEvent", (string eventName) =>
        {
            NarrativeManager.Instance.INKEventsManager.TakeINKEvent(eventName);
        });
    }
  
}
