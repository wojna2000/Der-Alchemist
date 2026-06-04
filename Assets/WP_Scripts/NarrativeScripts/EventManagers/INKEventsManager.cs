using System;
using UnityEngine;
using UnityEngine.Events;
[Serializable]
public class INKEventsManager
{

    public UnityEvent<int> OnQuestStart;
    public UnityEvent<int> OnQuestCheck;
    public UnityEvent<int> OnQuestFinish;
    [SerializeField] Client clientTestStage2;
    public void TakeINKEvent(string eventName)
    {
        Debug.Log("TakeINKEvent dzia³a");
        switch (eventName)
        {
            case ("test_Event"):
                ClientManager.Instance.PutNextClientInQueue(clientTestStage2, 1);
                break;
        }
    }

    public void QuestStart (int questID)
    {
        OnQuestStart.Invoke(questID);
    }

    public void QuestCheck(int questID)
    {
        OnQuestCheck.Invoke(questID);
    }
    public void QuestFinish (int questID)
    {
        OnQuestFinish.Invoke(questID);
    }
}
