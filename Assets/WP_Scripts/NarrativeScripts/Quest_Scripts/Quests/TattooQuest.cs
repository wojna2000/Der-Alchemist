using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class TattooQuest : Quest
{
    int tatooClientCured = 0;
    [Header("TattoQuest Settings:")]
    [SerializeField] int maxClientCuredToPass;

    [SerializeField] ClientsTag tattoTag;

    [SerializeField] List<Client> tattooClientsList;

    public override void QuestStart(Client clientData)
    {
        Debug.Log("Tattoo Quest Star!!!");
        for (int i = 0; i< 2; i++)
        {
            int random = UnityEngine.Random.Range(0, tattooClientsList.Count);
            Client client = tattooClientsList[random];
            ClientManager.Instance.PutNextClientInQueue(client, 1);
            tattooClientsList.Remove(client);
        }
        base.QuestStart(clientData);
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
        base.QuestComplete(clientData);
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
