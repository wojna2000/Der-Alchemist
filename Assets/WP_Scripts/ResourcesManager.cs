using UnityEngine;

public class ResourcesManager : MonoBehaviour
{
    public static ResourcesManager Instance;
    private void Awake()
    {
       if (Instance == null)
        {
            Instance = this;
        }
       else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
}
