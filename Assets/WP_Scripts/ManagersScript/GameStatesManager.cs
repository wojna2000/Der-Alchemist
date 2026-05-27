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

    public void ChangeGameState(GameState newGameState)
    {
        _gameState = newGameState;
    }
}
