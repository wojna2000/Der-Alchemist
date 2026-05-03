using System;
using UnityEngine;
[Serializable]
public class INKVariables 
{
    public string varName;
    public int varValue;

    public void InkToUnity()
    {
        varValue = (int)DialogueUiManager.story.variablesState[varName];
    }

    public void UnityToInk()
    {
        DialogueUiManager.story.variablesState[varName] = varValue;
    }
}
