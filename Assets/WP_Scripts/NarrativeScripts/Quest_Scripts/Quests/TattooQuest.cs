using System;
using UnityEngine;
[Serializable]
public class TattooQuest : Quest
{
    int tatooClientCured = 0;
    [Header("TattoQuest Settings:")]
    [SerializeField] int maxClientCuredToPass;

    [SerializeField] ClientsTag tattoTag;

    public override void QuestStart(Client clientData)
    {
        questActive = true;
    }
    public override void QuestCheck(Client clientData, HealStates healState)
    {
        foreach(var tag in clientData.clientsTags)
        {
            bool clientHelped = healState == HealStates.Cured || healState == HealStates.halfCured;
            if (tag == tattoTag && clientHelped)
            {
                tatooClientCured++;
            }
        }
    }

    public override void QuestComplete(Client clientData)
    {
        questActive = false;
        questFinished = true;
    }

    public override bool QuestFailedCheck()
    {
        if (tatooClientCured <= maxClientCuredToPass)
        {
            return false;
        }
        return true;
    }
}
