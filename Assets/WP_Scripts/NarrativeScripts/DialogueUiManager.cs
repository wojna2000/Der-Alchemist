using UnityEngine;
using TMPro;
using Ink.Runtime;

public class DialogueUiManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dialogueTXTWindow;

    [Header("Ink StetUp")]
    [SerializeField] private TextAsset inkJson;

    private Story story;

    private bool proceedingDialogue = false;

    private void Awake()
    {
        story = new Story(inkJson.text);
    }
    private void OnEnable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnEnterDialogue += EnterDialogue;

        NarrativeManager.Instance.dialogueEventManager.OnChoiceMade += ChoiceInDialogue;
    }

    private void OnDisable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnEnterDialogue -= EnterDialogue;

        NarrativeManager.Instance.dialogueEventManager.OnChoiceMade -= ChoiceInDialogue;
    }
    private void EnterDialogue(string knotName)
    {
        if (proceedingDialogue) return;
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
        else
        {
            EndDialogue(); 
        }
    }

    private void ChoiceInDialogue(int choiceIndex)
    {
        story.ChooseChoiceIndex(choiceIndex);
        ContinueOrEndStory();
    }

    public void EndDialogue()
    {
        story.ResetState();
        proceedingDialogue = false;
        dialogueTXTWindow.text = "";
    }
}
