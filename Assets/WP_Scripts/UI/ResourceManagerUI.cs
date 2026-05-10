using UnityEngine;

public class ResourceManagerUI : MonoBehaviour
{
    [SerializeField] GameObject UIPanel;


    private void Start()
    {
        CloseResourceUI();
    }
    public void ShowResourceUI()
    {
        UIPanel.SetActive(true);
    }

    public void CloseResourceUI()
    {
        UIPanel.SetActive(false);
    }
}
