using System;
using UnityEngine;

public class GameStatesManager : MonoBehaviour
{
    public static GameStatesManager instance;

    private static GameState _gameState;

    public static GameState GameState
    {
        get => _gameState;
        set 
        {
        if (_gameState != value)
            {
                _gameState = value;
                OnGameStateChange?.Invoke();
            }
        }
    }

    [SerializeField] GameState startGameState;

    public static event Action OnGameStateChange;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else if(instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _gameState = startGameState;
        Debug.Log("Current Game State: " + GameState);
    }
    public void ChangeGameState(int enumIndex)
    {
        if (enumIndex == 0)
        {
           _gameState = GameState.DialogueState;
        }
        else if (enumIndex == 1)
        {
            _gameState = GameState.PotionMaking;
        }
        else if(enumIndex == 2)
        {
            _gameState = GameState.ResourceManagment;
        }
        else if(enumIndex == 3)
        {
            _gameState = GameState.WaitingForClient;
        }
        else if(enumIndex == 4)
        {
            _gameState = GameState.BeginOfTheGame;
        }
        OnGameStateChange?.Invoke();
    }
}
