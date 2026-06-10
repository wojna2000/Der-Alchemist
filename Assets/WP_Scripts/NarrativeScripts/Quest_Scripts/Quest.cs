using System;
using UnityEngine;

[Serializable]
public abstract class Quest
{
    public bool questActive;

    public bool questFinished = false;

    public int questID;


    public virtual void Start()
    {

    }
    public virtual void QuestStart(Client clientData)
    {
        questActive = true;
    }

    public abstract void QuestCheck(Client clientData, HealStates healState);

    public virtual void QuestComplete(Client clientData)
    {
        questActive = false;
        questFinished = true;
    }

    public abstract bool QuestFailedCheck();
    
}
