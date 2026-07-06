using UnityEngine;
using TMPro;
using Ink.Runtime;
using System.Collections;
using UnityEngine.InputSystem;

public class DialogueUiManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dialogueTXTWindow;

    [Header("Ink StetUp")]
    [SerializeField] private TextAsset inkJson;

    private string activeNPCKnot;

    public static Story story;

    [Header("DialogueTools")]
    [SerializeField] TypeWriterTool typeWriterTool;
    private bool proceedingDialogue = false;
    private bool proceedingClient = false;


    private void Awake()
    {
        story = new Story(inkJson.text);
    }
    private void Start()
    {
        BindINKActions();
    }
    private void OnEnable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnEnterDialogue += EnterDialogue;

        NarrativeManager.Instance.dialogueEventManager.OnChoiceMade += ChoiceInDialogue;

        ClientManager.Instance.clientsEvents.OnClientFinished += ClientEnded;

        InputManager.Instance.OnLMBClicked.action.canceled += ContiniueStoryClick;



    }

    private void OnDisable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnEnterDialogue -= EnterDialogue;

        NarrativeManager.Instance.dialogueEventManager.OnChoiceMade -= ChoiceInDialogue;

        ClientManager.Instance.clientsEvents.OnClientFinished -= ClientEnded;

        InputManager.Instance.OnLMBClicked.action.performed -= ContiniueStoryClick;


    }
    private void EnterDialogue(string knotName)
    {
        if (proceedingDialogue)
        {
            return;
        }
        if(GameStatesManager.GameState != GameState.DialogueState)
        {
            StartCoroutine(WaitForDialogueState());
            return;
        }
        activeNPCKnot = knotName;
        NarrativeManager.Instance.UnityToInk(activeNPCKnot);
        GameStatesManager.GameState = GameState.DialogueState;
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
        if (story.canContinue || typeWriterTool.typingFinished == false)
        {
            if (typeWriterTool.typingFinished)
            {
                typeWriterTool.typeText(story.Continue());
            }
            else
            {
                typeWriterTool.SpeedUp();
            }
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
            GameStatesManager.GameState = GameState.PotionMaking;
            StartCoroutine(WaitForPotionGive());
        }

       
    }

    private void ContiniueStoryClick(InputAction.CallbackContext context)
    {
        if (!proceedingDialogue)
        {
            return;
        }
        ContinueOrEndStory();
        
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

    private void BindINKActions()
    {
        story.BindExternalFunction("StartEvent", (string eventName) =>
        {
            NarrativeManager.Instance.INKEventsManager.TakeINKEvent(eventName);
        });
        story.BindExternalFunction("StartQuest", (int questIndex) =>
        {
            NarrativeManager.Instance.INKEventsManager.QuestStart(questIndex);
        });
        story.BindExternalFunction("CheckQuestStatus", (int questIndex) =>
        {
            NarrativeManager.Instance.INKEventsManager.QuestCheck(questIndex);
        });
        story.BindExternalFunction("FinishQuest", (int questIndex) =>
        {
            NarrativeManager.Instance.INKEventsManager.QuestFinish(questIndex);
        });

        story.BindExternalFunction("UnlockNote", (int noteIndex) =>
        {
            NarrativeManager.Instance.INKEventsManager.NoteUnlocked(noteIndex);
        });

        story.BindExternalFunction("Pause", () =>
        {
            Debug.Log("Dialogue Break");

        });
        story.BindExternalFunction("EmotionChange", (int emotionIndex) =>
        {
            NarrativeManager.Instance.INKEventsManager.EmotionChange(emotionIndex);

        });

    }
    IEnumerator WaitForDialogueState()
    {
        while (GameStatesManager.GameState != GameState.DialogueState)
        {
            yield return new WaitForEndOfFrame();
        }
        EnterDialogue(ClientScript.clientDataSO.DialogueKnotName);
    }
}
