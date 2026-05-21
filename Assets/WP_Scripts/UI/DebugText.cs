using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
public class DebugText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textDebug;


    private void Start()
    {
        textDebug.text = "";
    }
    public void SetText(string text)
    {
        StopAllCoroutines();
        textDebug.text = text; 
        StartCoroutine(ResetTXT());
    }

    IEnumerator ResetTXT()
    {
        yield return new WaitForSeconds(5);
        textDebug.text = "";
    }
}
