using System;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;
[Serializable]
public class TattooQuest : Quest
{
    int tatooClientCured = 0;
    [Header("TattoQuest Settings:")]
    [SerializeField] int maxClientCuredToPass;

    [SerializeField] ClientsTag tattoTag;

    [SerializeField] Client thisClientSO;
    [SerializeField] List<Client> tattooClientsList;

    [SerializeField] GameObject questPage;
    public override void Start()
    {
        questPage.SetActive(false);
    }
    public override void QuestStart(Client clientData)
    {
        Debug.Log("Tattoo Quest Start!!!");
        questPage.SetActive(true);
        for (int i = 0; i< 2; i++)
        {
            int random = UnityEngine.Random.Range(0, tattooClientsList.Count);
            Client client = tattooClientsList[random];
            ClientManager.Instance.PutNextClientInQueue(client, 1);
            tattooClientsList.Remove(client);
        }
        ClientManager.Instance.PutNextClientInQueue(thisClientSO, 2);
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
                foreach (var inkVar in NarrativeManager.Instance.varsTablesofNPCs)
                {
                    if (inkVar.NPCName == "Herold_KCK")
                    {
                        foreach (var goalVar in inkVar.NPCiNKVars)
                        {
                            if (goalVar.varName == "Herold_KCK_tatooClientCured_VAR")
                            {
                                goalVar.varValue = tatooClientCured;
                            }
                        }
                    }
                }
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
