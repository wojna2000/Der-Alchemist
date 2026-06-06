using System;
using System.Linq;
using TMPro;
using UnityEngine;

[Serializable]
public class PlayerNotesPage
{
    [SerializeField] string defaultText;
    string textEmpty = "";
    [SerializeField] TextMeshProUGUI notesTxt;


    public void OnEnable()
    {
        ResetNotesPage();

        NarrativeManager.Instance.INKEventsManager.OnNoteUnlocked += AddNotes;
    }

    public void OnDisable()
    {
        NarrativeManager.Instance.INKEventsManager.OnNoteUnlocked -= AddNotes;
    }
    public void ResetNotesPage()
    {
        notesTxt.text = defaultText;
    }

     void AddNotes(int noteID)
    {
        if (notesTxt.text == defaultText)
        {
            notesTxt.text = textEmpty;
        }
        else
        {
            notesTxt.text += "\n\n";
        }
        if (noteID < 0 || noteID >= ClientScript.clientDataSO.journalNotes.Length)
        {
            Debug.LogWarning(ClientScript.clientDataSO.name + " Odblokowuje nie istniej¹c¹ notatkê!!!");
            return;
        }
        notesTxt.text += ClientScript.clientDataSO.journalNotes[noteID].text;
    }
    
}
