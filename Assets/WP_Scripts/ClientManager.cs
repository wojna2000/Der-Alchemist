using UnityEngine;

public class ClientManager : MonoBehaviour
{

    public static ClientManager Instance;
    public ClientsEvents clientsEvents = new ClientsEvents();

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
