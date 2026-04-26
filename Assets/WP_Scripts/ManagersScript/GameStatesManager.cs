using UnityEngine;

public class GameStatesManager : MonoBehaviour
{
    public static GameStatesManager instance;

    public static GameState gameState;

    [SerializeField] GameState startGameState;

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
        gameState = newGameState;
    }
}
