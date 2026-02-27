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
    }

    private void OnDisable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnEnterDialogue -= EnterDialogue;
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
        else
        {
            story.ResetState();
            proceedingDialogue = false;
            dialogueTXTWindow.text = "";
        }
    }
}
