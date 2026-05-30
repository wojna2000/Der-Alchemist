using UnityEngine;

public class ClientWindow : MonoBehaviour
{
    public GameObject headPlace;
    public GameObject bodyPlace;

    [SerializeField] NPCSpritesSet[] HumanSpritesSet;
    [SerializeField] NPCSpritesSet[] ElvesSpritesSet;
    [SerializeField] NPCSpritesSet[] HalflingsSpritesSet;
    [SerializeField] NPCSpritesSet[] OrcSpritesSet;
    [SerializeField] NPCSpritesSet[] DwarfSpritesSet;
    [SerializeField] NPCSpritesSet[] LacertanSpritesSet;
    
    private void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
