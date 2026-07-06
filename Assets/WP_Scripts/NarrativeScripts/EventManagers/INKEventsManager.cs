using System;
using UnityEngine;
using UnityEngine.Events;
[Serializable]
public class INKEventsManager
{

    public event Action<int> OnQuestStart;
    public event Action<int> OnQuestCheck;
    public event Action<int> OnQuestFinish;

    public event Action<int> OnNoteUnlocked;

    public event Action<int> OnEmotionChange;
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
        OnQuestStart?.Invoke(questID);
    }

    public void QuestCheck(int questID)
    {
        OnQuestCheck?.Invoke(questID);
    }
    public void QuestFinish (int questID)
    {
        OnQuestFinish?.Invoke(questID);
    }

    public void NoteUnlocked(int noteID)
    {
        OnNoteUnlocked?.Invoke(noteID);
    }
    public void EmotionChange (int emotionID)
    {
        OnEmotionChange?.Invoke(emotionID);
    }
}
