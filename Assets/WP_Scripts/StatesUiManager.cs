using UnityEngine;

public class StatesUiManager : MonoBehaviour
{
    [SerializeField] GameObject[] gameObjectsToHideOnNoPotionState;


    private void Start()
    {
        RefreshObjects();
    }

    private void OnEnable()
    {
        GameStatesManager.OnGameStateChange += RefreshObjects;
    }

    private void OnDisable()
    {
        GameStatesManager.OnGameStateChange -= RefreshObjects;
    }


    void RefreshObjects()
    {
        if (GameStatesManager.GameState != GameState.PotionMaking)
        {
            foreach (var objekt in gameObjectsToHideOnNoPotionState)
            {
                objekt.SetActive(false);
            }
        }
        else
        {
            foreach (var objekt in gameObjectsToHideOnNoPotionState)
            {
                objekt.SetActive(true);
            }
        }
    }
}
