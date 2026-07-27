using UnityEngine;

public class ButtonDebugScript : MonoBehaviour
{
    [SerializeField] string func1TXT;
    [SerializeField] string func2TXT;
    public void Function1()
    {
        Debug.Log(func1TXT);
    }

    public void Function2()
    {
        Debug.Log(func2TXT);
    }
}
