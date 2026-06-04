<<<<<<< HEAD
using UnityEngine;

=======
using System;
using UnityEngine;

[Serializable]
>>>>>>> wp-branch-programming
public abstract class Quest
{
    public bool questActive;

<<<<<<< HEAD
    public bool questFinished;
    public virtual void QuestCheck()
    {

    }

    public virtual void QuestComplete()
    {

    }

=======
    public bool questFinished = false;

    public int questID;

    public abstract void QuestStart(Client clientData);
    public abstract void QuestCheck(Client clientData, HealStates healState);

    public abstract void QuestComplete(Client clientData);

    public abstract bool QuestFailedCheck();
    
>>>>>>> wp-branch-programming
}
