using UnityEngine;

public class ClientManager : MonoBehaviour
{

    public static ClientManager Instance;

    [SerializeField] DayClientsList[] dayClientsLists;
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

    }

}
