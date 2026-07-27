using TMPro;
using UnityEngine;

public class NUMtxtTool : MonoBehaviour
{
    [SerializeField] string beginBaseText;
    [SerializeField] string endBaseText;

    [SerializeField] TextMeshProUGUI textObject;

    public void ChangeNumTXT(int  num)
    {
        textObject.text = beginBaseText + " " + num.ToString() + " " + endBaseText;
    }

    public void ChangeNumTXT(float num)
    {
        textObject.text = beginBaseText + " " + num.ToString() + " " + endBaseText;
    }
}
