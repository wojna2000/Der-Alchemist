using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class ClientManager : MonoBehaviour
{

    public static ClientManager Instance;
    public ClientsEvents clientsEvents = new ClientsEvents();

    int dayIndex = 0;
    int clientNumIndex = 0;
    [SerializeField] List<Client> clientsToUsePool;
    List<Client> clientsToUsePoolCurrentState;
    [SerializeField] DayClientsList[] dayClientsLists;

    public UnityEvent onNextDay;
    public UnityEvent onNextClient;
    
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
        clientsToUsePoolCurrentState = new List<Client>(clientsToUsePool);
        if (dayClientsLists[dayIndex].dailyClients[clientNumIndex] == null) TakeClientFromPool();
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
        if (clientNumIndex >= dayClientsLists[dayIndex].dailyClients.Count) NextDay();
        else GameStatesManager.instance.ChangeGameState(0);
        if (dayClientsLists[dayIndex].dailyClients[clientNumIndex] == null) TakeClientFromPool();
        clientsEvents.NextClientData(dayClientsLists[dayIndex].dailyClients[clientNumIndex]);
        onNextClient.Invoke();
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
    void TakeClientFromPool()
    {
        if (clientsToUsePoolCurrentState.Count <= 0)
        {
            Debug.Log("Gracz zu¿y³ wszystkich klientów w pooli, trzeba zresetowaæ");
            clientsToUsePoolCurrentState = new List<Client>(clientsToUsePool);
        }
        int index = Random.Range(0, clientsToUsePoolCurrentState.Count);
        dayClientsLists[dayIndex].dailyClients[clientNumIndex] = clientsToUsePoolCurrentState[index];
        clientsToUsePoolCurrentState.RemoveAt(index);
    }

   public void PutNextClientInQueue(Client clientData, int numDays)
    {
        int tempDay = dayIndex + numDays;
        while (tempDay >= dayClientsLists.Length)
        {
            tempDay--;
        }
        if (tempDay == dayIndex) return;
        for (int i = 0; i < dayClientsLists[tempDay].dailyClients.Count; i++)
        {
            if (dayClientsLists[tempDay].dailyClients[i] == null)
            {
                dayClientsLists[tempDay].dailyClients[i] = clientData;
                return;
            }
        }
        dayClientsLists[tempDay].dailyClients.Add(clientData);
    }

    public void Shuffle(int numDays)
    {
        int tempDay = dayIndex + numDays;
        while (tempDay >= dayClientsLists.Length)
        {
            tempDay--;
        }
        if (tempDay == dayIndex) return;
        ListTools.Shuffle(dayClientsLists[tempDay].dailyClients);
    }
   
}
