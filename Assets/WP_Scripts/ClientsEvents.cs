using UnityEngine;
using System;
public class ClientsEvents
{
    public event Action OnClientFinished;

    public event Action OnNewClient;
    public event Action<Client> OnNextClientData;
}
