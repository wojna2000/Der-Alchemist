
using System;
using UnityEngine;
[Serializable]
public class INKVarTable
{
    public string NPCName;
    public INKVariables[] NPCiNKVars;

    public void InkToUnity()
    {
        foreach (var NPCinkVar in NPCiNKVars)
        {
            NPCinkVar.InkToUnity();
        }
    }

    public void UnityToInk()
    {
        foreach (var NPCinkVar in NPCiNKVars)
        {
            NPCinkVar.UnityToInk();
        }
    }
}
