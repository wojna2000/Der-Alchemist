using UnityEngine;
using System;
using Ink.Runtime;

public class DialogueEventManager 
{
    public event Action<string> OnEnterDialogue;

    public event Action<Choice[]> OnChoiceDialogue;

    public event Action<int> OnChoiceMade;

    public void EnterDialogue(string knotName)
    {
        OnEnterDialogue?.Invoke(knotName);
    }

    public void ChoiceDialogue(Choice[] choices)
    {
        OnChoiceDialogue?.Invoke(choices);
    }

    public void MakeChoice(int choiceIndex)
    {
        OnChoiceMade?.Invoke(choiceIndex);
    }
}
