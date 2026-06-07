using UnityEngine;
using System.Collections;

public class ResourceManagerUI : MonoBehaviour
{
    [SerializeField] GameObject UIPanel;


    private void Start()
    {
        CloseResourceUI();
    }
    public void ShowResourceUI(float delayTime)
    {
        StartCoroutine(ShowUI(delayTime));
    }

    public void CloseResourceUI()
    {
        UIPanel.SetActive(false);
    }

    IEnumerator ShowUI(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        UIPanel.SetActive(true);
        ResourcesManager.Instance.RefreshUI();
    }
}
