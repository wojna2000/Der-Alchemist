using UnityEngine;
using UnityEngine.Events;

public class ClientManager : MonoBehaviour
{

    public static ClientManager Instance;
    public ClientsEvents clientsEvents = new ClientsEvents();

    int dayIndex = 0;
    int clientNumIndex = 0;

    [SerializeField] DayClientsList[] dayClientsLists;

    public UnityEvent onNextDay;
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

    }
    private void Start()
    {
        clientsEvents.NextClientData(dayClientsLists[dayIndex].dailyClients[clientNumIndex]);
    }

    private void OnEnable()
    {
        clientsEvents.OnClientFinished += NextClient;
    }

    private void OnDisable()
    {
        clientsEvents.OnClientFinished -= NextClient;
    }
    void NextClient()
    {
        clientNumIndex++;
        if (clientNumIndex >= dayClientsLists[dayIndex].dailyClients.Length) NextDay();
        clientsEvents.NextClientData(dayClientsLists[dayIndex].dailyClients[clientNumIndex]);
    }
    void NextDay()
    {
        dayIndex++;
        clientNumIndex = 0;
        if (dayIndex >= dayClientsLists.Length)
        {
            Debug.Log("That was last client, game restarted!!!");
            dayIndex = 0;
        }
        else
        {
            onNextDay.Invoke();
        }
    }

}
