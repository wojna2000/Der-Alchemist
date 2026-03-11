using UnityEngine;
using System;
public class ClientsEvents
{
    public event Action OnClientFinished;

    public event Action OnNewClient;
    public event Action<Client> OnNextClientData;

    public void ClientFinished()
    {
        OnClientFinished?.Invoke();
    }

    public void NewClient()
    {
        OnNewClient?.Invoke();
    }

    public void NextClientData(Client client)
    {
        OnNextClientData?.Invoke(client);
    }
}
