using UnityEngine;

public class HideAndShowTool : MonoBehaviour
{
    [SerializeField] bool hideOnStart = false;
    [SerializeField] GameObject gameObjectToHide;
    void Start()
    {
        if(hideOnStart)
        {
            gameObjectToHide.SetActive(false);
        }
    }

    public void HideObject()
    {
        gameObjectToHide.SetActive(false);
    }

    public void ShowObject()
    {
        gameObjectToHide.SetActive(true);
    }
}
