using UnityEngine;
using System;

public class DialogueEventManager 
{
    public event Action<string> OnEnterDialogue;

    public void EneterDialogue(string knotName)
    {
        OnEnterDialogue?.Invoke(knotName);
    }
}
