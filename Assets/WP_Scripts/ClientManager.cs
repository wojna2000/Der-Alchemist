using UnityEngine;

public class ClientManager : MonoBehaviour
{

    public static ClientManager Instance;
    public ClientsEvents clientsEvents = new ClientsEvents();

    int dayIndex = 0;
    int clientNumIndex = 0;

    [SerializeField] DayClientsList[] dayClientsLists;
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }
    void NextClient()
    {
        clientNumIndex++;
        if (clientNumIndex >= dayClientsLists[dayIndex].dailyClients.Length) NextDay();
    }
    void NextDay()
    {
        dayIndex++;
        clientNumIndex = 0;
        if(dayIndex >= dayClientsLists.Length)
        {
            Debug.Log("That was last client, game restarted!!!");
            dayIndex = 0;
        }
    }

}
