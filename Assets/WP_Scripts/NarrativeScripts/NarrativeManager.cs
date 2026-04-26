using UnityEngine;
using UnityEngine.Rendering;

public class NarrativeManager : MonoBehaviour
{
    public static NarrativeManager Instance;

    public DialogueEventManager dialogueEventManager;

    public INKFlagsTable[] flagsTablesofNPCs;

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

    private void Start()
    {
        InkToUnityAll();
    }

    public void InkToUnity(string npcName)
    {
        foreach (var item in flagsTablesofNPCs)
        {
            if (item.NPCName == npcName)
            {
                item.InkToUnity();
                return;
            }
        }
    }

    public void UnityToInk(string npcName)
    {
        foreach (var item in flagsTablesofNPCs)
        {
            if (item.NPCName == npcName)
            {
                item.UnityToInk();
                return;
            }
        }
    }

    void UnityToInkAll()
    {
        foreach (var item in flagsTablesofNPCs)
        {
           
                item.UnityToInk();
               
            
        }
    }
    void InkToUnityAll()
    {
        foreach (var item in flagsTablesofNPCs)
        {
            item.InkToUnity();
        }
    }


}
