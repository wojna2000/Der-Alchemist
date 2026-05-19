using UnityEngine;
using TMPro;
public class PrototypeMenu : MonoBehaviour
{
    public static PrototypeMenu Instance;

    [SerializeField] GameObject startPage;
    [SerializeField] TMP_Text textDebug;

    void Awake()
    {
        if (Instance == null) Instance = this;
        if (Instance != this) Destroy(this);
    }
    void Start()
    {
        startPage.SetActive(true);
        ShowText("");
    }

    public void CloseStartPage()
    {
        startPage.SetActive(false);
    }

    public void ShowText(string debugText)
    {
        textDebug.text = debugText;
    }
}
