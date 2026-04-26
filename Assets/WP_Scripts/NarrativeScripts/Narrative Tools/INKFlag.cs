using System;
using UnityEngine;
using Ink.Runtime;

[Serializable]
public class INKFlag
{
    public string flagName;
    public bool flagValue;

    public void InkToUnity()
    {
        flagValue = (bool)DialogueUiManager.story.variablesState[flagName]; 
    }

    public void UnityToInk()
    {
        DialogueUiManager.story.variablesState[flagName] = flagValue;
    }
}
