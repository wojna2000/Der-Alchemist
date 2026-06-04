using System;
using UnityEngine;
using MackySoft.SerializeReferenceExtensions;

[Serializable]
public class QuestManager
{
    [SerializeReference, SubclassSelector]
    public Quest[] gameQuests;


    public void AllQuestsCheck(Client clientData, HealStates healState)
    {
        Debug.Log("Quest Checking active!");
        foreach (var quest in gameQuests)
        {
            if (quest.questActive)
            {
                Debug.Log("Checking active quest - Id: " + quest.questID);
                quest.QuestCheck(clientData, healState);
            }
        }
    }
}
