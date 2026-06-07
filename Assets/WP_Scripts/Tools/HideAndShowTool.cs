using UnityEngine;

public class HideAndShowTool : MonoBehaviour
{
    [SerializeField] bool hideOnStart = false;
    void Start()
    {
        if(hideOnStart)
        {
            gameObject.SetActive(false);
        }
    }

    public void HideObject()
    {
        gameObject.SetActive(false);
    }

    public void ShowObject()
    {
        gameObject.SetActive(true);
    }
}
