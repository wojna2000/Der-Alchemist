using System;
using TMPro;
using UnityEngine;

[Serializable]
public class PlayeNotesPage
{
    [SerializeField] string defaultText;
    string textEmpty = "";
    [SerializeField] TextMeshProUGUI notesTxt;

    public void ResetNotesPage()
    {
        notesTxt.text = defaultText;
    }

     void AddNotes(TextAsset newNote)
    {
        if (notesTxt.text == defaultText)
        {
            notesTxt.text = textEmpty;
        }
        else
        {
            notesTxt.text += "/n";
        }
        notesTxt.text += newNote.text;
    }
    
}
