using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Ink.Runtime;
using System.Collections;

public class ChoiceButtonsContainer : MonoBehaviour
{
    [SerializeField] Button[] choiceButtons;

    private TMP_Text[] buttonsTXTs;

    bool delayWorked = false;
    private void Start()
    {
        //makeing all buttons inactive on start
        HideButtons();

        buttonsTXTs = new TMP_Text[choiceButtons.Length];

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            buttonsTXTs[i] = choiceButtons[i].GetComponentInChildren<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnChoiceDialogue += ChoiceSetUp;
    }

    private void OnDisable()
    {
        NarrativeManager.Instance.dialogueEventManager.OnChoiceDialogue -= ChoiceSetUp;
    }

    public void ChoiceSetUp(Choice[] currentChoices)
    {
        if ( currentChoices.Length > choiceButtons.Length )
        {
            Debug.LogWarning("Not enough ChoiceButtons!!!");
            return;
        }

        for (int i = 0;i < currentChoices.Length;i++)
        {
            choiceButtons[i].gameObject.SetActive(true);
            buttonsTXTs[i].text = currentChoices[i].text;
        }
        if ( delayWorked ) return;
        delayWorked = true;
        /*
        foreach (var butoon in choiceButtons)
        {
            butoon.interactable = false;
        }
        StartCoroutine(ChoiceDelay());
        */
    }

    public void MakeChoice(int choiceIndex)
    {
        delayWorked = false;
        NarrativeManager.Instance.dialogueEventManager.MakeChoice(choiceIndex);
    }

    public void HideButtons()
    {
        foreach (var button in choiceButtons)
        {
            button.gameObject.SetActive(false);
        }
    }

    IEnumerator ChoiceDelay()
    {
        yield return new WaitForSeconds(1);
        foreach (var butoon in choiceButtons)
        {
            butoon.interactable = true;
        }
    }
}
