using UnityEngine;
using System;

public class DialogueEventManager 
{
    public event Action<string> OnEnterDialogue;

    public void EnterDialogue(string knotName)
    {
        OnEnterDialogue?.Invoke(knotName);
    }
}
