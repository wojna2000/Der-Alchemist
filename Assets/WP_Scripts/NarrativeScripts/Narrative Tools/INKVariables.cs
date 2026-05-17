using System;
using UnityEngine;
using Ink.Runtime;

[Serializable]
public class INKVariables 
{
    public string varName;
    public int varValue;

    public void InkToUnity()
    {
        Debug.Log("Vars transported from Ink to Unity");
        varValue = (int)DialogueUiManager.story.variablesState[varName];
    }

    public void UnityToInk()
    {
        Debug.Log("Vars transported from Unity to Ink");
        DialogueUiManager.story.variablesState[varName] = varValue;
    }
}
