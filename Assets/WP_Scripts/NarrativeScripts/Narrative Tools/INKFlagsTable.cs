using System;
using UnityEngine;
[Serializable]
public class INKFlagsTable
{
  public string NPCName;
  public INKFlag[] NPCiNKFlags;

    public void InkToUnity()
    {
        foreach(var NPCinkFlag in NPCiNKFlags)
        {
            NPCinkFlag.InkToUnity();
        }
    }

    public void UnityToInk()
    {
        foreach (var NPCinkFlag in NPCiNKFlags)
        {
            NPCinkFlag.UnityToInk();
        }
    }
}
