using UnityEngine;
using TMPro;
public class DebugText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textDebug;


    private void Start()
    {
        textDebug.text = "";
    }
    public void SetText(string text)
    {
        textDebug.text = text; 
    }
}
