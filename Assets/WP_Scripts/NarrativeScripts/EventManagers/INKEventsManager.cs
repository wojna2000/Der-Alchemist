using System;
using UnityEngine;
using UnityEngine.Events;
[Serializable]
public class INKEventsManager
{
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
}
