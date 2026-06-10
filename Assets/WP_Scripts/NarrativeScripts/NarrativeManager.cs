using UnityEngine;
using UnityEngine.Rendering;

public class NarrativeManager : MonoBehaviour
{
    public static NarrativeManager Instance;

    [Header("Dialouge Tools")]
    public DialogueEventManager dialogueEventManager;
    public INKEventsManager INKEventsManager;

    [Header("Dialouge flags and vars")]
    public INKFlagsTable[] flagsTablesofNPCs;
    public INKVarTable[] varsTablesofNPCs;

    [Header("Quest Tools")]
    public QuestManager questManager;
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
        questManager.QuestsStart();
    }
    private void OnEnable()
    {
        INKEventsManager.OnQuestStart += questManager.StartQuest;
    }
    private void OnDisable()
    {
        INKEventsManager.OnQuestStart -= questManager.StartQuest;
    }

    public void InkToUnity(string npcName)
    {
        foreach (var item in flagsTablesofNPCs)
        {
            if (item.NPCName == npcName)
            {
                item.InkToUnity();
                Debug.Log("Zaktualizowano flagi w Inku dla " + npcName);
                break;
            }
        }

        foreach (var item in varsTablesofNPCs)
        {
            if (item.NPCName == npcName)
            {
                Debug.Log("Zaktualizowano vary w Inku dla " + npcName);
                item.InkToUnity();
                break;
            }
        }
    }

    public void UnityToInk(string npcName)
    {
        foreach (var item in flagsTablesofNPCs)
        {
            if (item.NPCName == npcName)
            {
                Debug.Log("Zaktualizowano flagi dla " + npcName);
                item.UnityToInk();
                break;
            }
        }

        foreach (var item in varsTablesofNPCs)
        {
            if (item.NPCName == npcName)
            {
                Debug.Log("Zaktualizowano vary dla " + npcName);
                item.UnityToInk();
                break;
            }
        }
    }

    void UnityToInkAll()
    {
        foreach (var item in flagsTablesofNPCs)
        {
           
                item.UnityToInk();
               
            
        }
        foreach (var item in varsTablesofNPCs)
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

        foreach (var item in varsTablesofNPCs)
        {
            item.InkToUnity();
        }
    }


}
