using UnityEngine;

public class DialoguePanelManager : MonoBehaviour
{
    public GameObject DialoguePanel;

    
    void OnEnable()
    {
        GameStatesManager.OnGameStateChange += PanelManagement;
    }

    void OnDisable()
    {
        GameStatesManager.OnGameStateChange -= PanelManagement;
    }
   
    private void PanelManagement()
    {
        if (GameStatesManager.GameState != GameState.DialogueState)
        {
            DialoguePanel.SetActive(false);
        }
        else
        {
            DialoguePanel.SetActive(true);
        }
    }
}
