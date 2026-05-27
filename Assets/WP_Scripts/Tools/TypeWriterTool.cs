using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class TypeWriterTool: MonoBehaviour
{
    public bool typingFinished = true;

    [SerializeField] float normalPace;
    [SerializeField] float fastPace;

    [SerializeField] TextMeshProUGUI dialogueTXT;

    private float currentPace;
    
    public void typeText(string text)
    {
        if (!typingFinished)
        {
            return;
        }
        currentPace = normalPace;
        typingFinished = false;

        StartCoroutine(TypeString(text));

        
    }

    public void SpeedUp()
    {
        currentPace = fastPace;
    }

    IEnumerator TypeString(string text)
    {
        dialogueTXT.text = text;

        dialogueTXT.ForceMeshUpdate();

        int totalChars = dialogueTXT.textInfo.characterCount;
        dialogueTXT.maxVisibleCharacters = 0;
        for (int i = 0; i <= totalChars; i++)
        {
            dialogueTXT.maxVisibleCharacters = i;
           yield return new WaitForSeconds(currentPace);
        }
        typingFinished = true;
    }
}
