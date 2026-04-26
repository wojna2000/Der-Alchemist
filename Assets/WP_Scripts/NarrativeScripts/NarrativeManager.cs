using UnityEngine;

public class NarrativeManager : MonoBehaviour
{
    public static NarrativeManager Instance;

    public DialogueEventManager dialogueEventManager;

    void Awake()
    {
        //singeltone setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        //Events classes initialize
        dialogueEventManager = new DialogueEventManager();


    }
    
}
