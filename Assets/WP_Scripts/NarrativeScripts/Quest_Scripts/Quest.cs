using UnityEngine;

public abstract class Quest
{
    public bool questActive;

    public bool questFinished;
    public virtual void QuestCheck()
    {

    }

    public virtual void QuestComplete()
    {

    }

}
