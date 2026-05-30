using UnityEngine;

public class ClientWindow : MonoBehaviour
{
    public SpriteRenderer headPlace;
    public SpriteRenderer bodyPlace;
    public SpriteRenderer hairPlace;

    [SerializeField] NPCSpritesSet[] HumanSpritesSet;
    [SerializeField] NPCSpritesSet[] ElvesSpritesSet;
    [SerializeField] NPCSpritesSet[] HalflingSpritesSet;
    [SerializeField] NPCSpritesSet[] OrcSpritesSet;
    [SerializeField] NPCSpritesSet[] DwarfSpritesSet;
    [SerializeField] NPCSpritesSet[] LacertanSpritesSet;

    int positionIndex;
    
    private void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }

    public void ClientSetUp(Client clientData)
    {
        switch (clientData.clientRace)
        {
            case RacesEnum.Orc:
                positionIndex = Random.Range(0, OrcSpritesSet.Length);
                headPlace.sprite = OrcSpritesSet[positionIndex].headSprite;
                bodyPlace.sprite = OrcSpritesSet[positionIndex].bodySprite;
                hairPlace.sprite = OrcSpritesSet[positionIndex].hairSprite;
                break;

            case RacesEnum.Human:
                positionIndex = Random.Range(0, HumanSpritesSet.Length);
                headPlace.sprite = HumanSpritesSet[positionIndex].headSprite;
                bodyPlace.sprite = HumanSpritesSet[positionIndex].bodySprite;
                hairPlace.sprite = HumanSpritesSet[positionIndex].hairSprite;
                break;

            case RacesEnum.Dwarf:
                positionIndex = Random.Range(0, DwarfSpritesSet.Length);
                headPlace.sprite = DwarfSpritesSet[positionIndex].headSprite;
                bodyPlace.sprite = DwarfSpritesSet[positionIndex].bodySprite;
                hairPlace.sprite = DwarfSpritesSet[positionIndex].hairSprite;
                break;

            case RacesEnum.Halfling:
                positionIndex = Random.Range(0, HalflingSpritesSet.Length);
                headPlace.sprite = HalflingSpritesSet[positionIndex].headSprite;
                bodyPlace.sprite = HalflingSpritesSet[positionIndex].bodySprite;
                hairPlace.sprite = HalflingSpritesSet[positionIndex].hairSprite;
                break;

            case RacesEnum.Lizard:
                positionIndex = Random.Range(0, LacertanSpritesSet.Length);
                headPlace.sprite = LacertanSpritesSet[positionIndex].headSprite;
                bodyPlace.sprite = LacertanSpritesSet[positionIndex].bodySprite;
                hairPlace.sprite = LacertanSpritesSet[positionIndex].hairSprite;
                break;

            case RacesEnum.Elf:
                positionIndex = Random.Range(0, ElvesSpritesSet.Length);
                headPlace.sprite = ElvesSpritesSet[positionIndex].headSprite;
                bodyPlace.sprite = ElvesSpritesSet[positionIndex].bodySprite;
                hairPlace.sprite = ElvesSpritesSet[positionIndex].hairSprite;
                break;
        }
    }
  }
    

