using System;
using UnityEngine;

[Serializable]
public abstract class Quest
{
    public bool questActive;

    public bool questFinished = false;

    public abstract void QuestCheck(Client clientData, HealStates healState);

    public abstract void QuestComplete(Client clientData);

    public abstract bool QuestFailedCheck();
    
}
