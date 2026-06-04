using UnityEngine;

public class ClientWindow : MonoBehaviour
{
    public SpriteRenderer headPlace;
    public SpriteRenderer bodyPlace;
    public SpriteRenderer hairPlace;

    [Header("Heads anf Hairs of Npcs:")]
    [SerializeField] NPCHeadSpriteSet[] HumanHeadSpritesSet;
    [SerializeField] NPCHeadSpriteSet[] ElvesHeadSpritesSet;
    [SerializeField] NPCHeadSpriteSet[] HalflingHeadSpritesSet;
    [SerializeField] NPCHeadSpriteSet[] OrcHeadSpritesSet;
    [SerializeField] NPCHeadSpriteSet[] DwarfHeadSpritesSet;
    [SerializeField] NPCHeadSpriteSet[] LacertanHeadSpritesSet;

    [Header("Bodies of Npcs:")]
    [SerializeField] Sprite[] HumanBodySprites;
    [SerializeField] Sprite[] ElvesBodySprites;
    [SerializeField] Sprite[] HalflingBodySprites;
    [SerializeField] Sprite[] OrcBodySprites;
    [SerializeField] Sprite[] DwarfBodySprites;
    [SerializeField] Sprite[] LacertanBodySprites;

    [SerializeField] GameObject placeHolderTattooSprite;
    int positionIndexHead;
    int positionIndexBody;
    
    private void Start()
    {
        ResetWindow();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
    public void ResetWindow()
    {
        headPlace.sprite = null;
        bodyPlace.sprite = null;
        hairPlace.sprite = null;

        placeHolderTattooSprite.SetActive(false);
    }
    public void ClientSetUp(Client clientData)
    {
        if (clientData.npcSpriteSet.headSprite != null && clientData.npcSpriteSet.bodySprite != null)
        {
            headPlace.sprite = clientData.npcSpriteSet.headSprite;
            bodyPlace.sprite = clientData.npcSpriteSet.bodySprite;
            hairPlace.sprite = clientData.npcSpriteSet.bodySprite;
        }
        else
        {
            switch (clientData.clientRace)
            {
                case RacesEnum.Orc:
                    positionIndexHead = Random.Range(0, OrcHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, OrcBodySprites.Length);
                    headPlace.sprite = OrcHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlace.sprite = OrcBodySprites[positionIndexBody];
                    hairPlace.sprite = OrcHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Human:
                    positionIndexHead = Random.Range(0, HumanHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, HumanBodySprites.Length);
                    headPlace.sprite = HumanHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlace.sprite = HumanBodySprites[positionIndexBody];
                    hairPlace.sprite = HumanHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Dwarf:
                    positionIndexHead = Random.Range(0, DwarfHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, DwarfBodySprites.Length);
                    headPlace.sprite = DwarfHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlace.sprite = DwarfBodySprites[positionIndexBody];
                    hairPlace.sprite = DwarfHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Halfling:
                    positionIndexHead = Random.Range(0, HalflingHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, HalflingBodySprites.Length);
                    headPlace.sprite = HalflingHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlace.sprite = HalflingBodySprites[positionIndexBody];
                    hairPlace.sprite = HalflingHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Lizard:
                    positionIndexHead = Random.Range(0, LacertanHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, LacertanBodySprites.Length);
                    headPlace.sprite = LacertanHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlace.sprite = LacertanBodySprites[positionIndexBody];
                    hairPlace.sprite = LacertanHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Elf:
                    positionIndexHead = Random.Range(0, ElvesHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, ElvesBodySprites.Length);
                    headPlace.sprite = ElvesHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlace.sprite = ElvesBodySprites[positionIndexBody];
                    hairPlace.sprite = ElvesHeadSpritesSet[positionIndexHead].hairSprite;
                    break;
            }
        }
        foreach (var tag in clientData.clientsTags)
        {
            if (tag == ClientsTag.tattooTag)
            {
                placeHolderTattooSprite.SetActive(true);
            }
        }
    }
  }
    

