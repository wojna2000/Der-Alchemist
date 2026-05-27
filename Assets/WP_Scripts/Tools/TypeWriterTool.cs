using UnityEngine;
using TMPro;
using System;
[Serializable]
public class TypeWriterTool
{
    public bool typingFinished = true;
    

    public void typeText(string text)
    {
        typingFinished = false;
    }
}
