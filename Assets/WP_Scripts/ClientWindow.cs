using UnityEngine;

public class ClientWindow : MonoBehaviour
{
    SpriteRenderer headPlaceCurrent;
    SpriteRenderer bodyPlaceCurrent;
    SpriteRenderer backHairPlaceCurrent;

    [SerializeField] SpriteRenderer humanHeadPlace;
    [SerializeField] SpriteRenderer humanBodyPlace;
    [SerializeField] SpriteRenderer humanBackHairPlace;

    [SerializeField] SpriteRenderer orcHeadPlace;
    [SerializeField] SpriteRenderer orcBodyPlace;
    [SerializeField] SpriteRenderer orcBackHairPlace;

    [SerializeField] SpriteRenderer elfHeadPlace;
    [SerializeField] SpriteRenderer elfBodyPlace;
    [SerializeField] SpriteRenderer elfHairPlace;

    [SerializeField] SpriteRenderer lacertanHeadPlace;
    [SerializeField] SpriteRenderer lacertanBodyPlace;
    [SerializeField] SpriteRenderer lacertanHairPlace;

    [SerializeField] SpriteRenderer lowHeadPlace;
    [SerializeField] SpriteRenderer lowBodyPlace;
    [SerializeField] SpriteRenderer lowBackHairPlace;


    [Header("NEW Heads and Hairs of Npcs:")]
    [SerializeField] HeadSet[] humansHeadSets;
    [SerializeField] HeadSet[] elvesHeadSets;
    [SerializeField] HeadSet[] halflingsHeadSets;
    [SerializeField] HeadSet[] orcsHeadSets;
    [SerializeField] HeadSet[] dwarfsHeadSets;
    [SerializeField] HeadSet[] lacertansHeadSets;

    [Header("OLD Heads and Hairs of Npcs:")]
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

    private HeadSet currentHeadSet;
    int positionIndexHead;
    int positionIndexBody;
    
    private void Start()
    {
        ResetWindow();
    }

    private void OnEnable()
    {
        NarrativeManager.Instance.INKEventsManager.OnEmotionChange += ChangeClientEmotions;
    }

    private void OnDisable()
    {
        NarrativeManager.Instance.INKEventsManager.OnEmotionChange -= ChangeClientEmotions;
    }
    public void ResetWindow()
    {
        humanHeadPlace.sprite = null;
        humanBodyPlace.sprite = null;
        humanBackHairPlace.sprite = null;

        lowHeadPlace.sprite = null;
        lowBodyPlace.sprite = null;
        lowBackHairPlace.sprite = null;

        orcHeadPlace.sprite = null;
        orcBodyPlace.sprite = null;
        orcBackHairPlace.sprite = null;

        elfHeadPlace.sprite= null;
        elfBodyPlace.sprite = null;
        elfHairPlace.sprite = null;

        lacertanHeadPlace.sprite = null;
        lacertanBodyPlace.sprite = null;
        lacertanHairPlace.sprite= null;

        placeHolderTattooSprite.SetActive(false);

        currentHeadSet = null;
    }
    public void ClientSetUp(Client clientData)
    {
        ChooseSpriteRenderers(clientData);
        if (clientData.npcSpriteSet.headSet != null && clientData.npcSpriteSet.bodySprite != null)
        {
            currentHeadSet = clientData.npcSpriteSet.headSet;
            headPlaceCurrent.sprite = currentHeadSet.neutralHead;
            backHairPlaceCurrent.sprite = currentHeadSet.backHairSprite;
            bodyPlaceCurrent.sprite = clientData.npcSpriteSet.bodySprite;
        }
        //Old method, it will be deleted in the future!!!
        else if (clientData.npcSpriteSet.headSprite != null && clientData.npcSpriteSet.bodySprite != null)
        {
            headPlaceCurrent.sprite = clientData.npcSpriteSet.headSprite;
            bodyPlaceCurrent.sprite = clientData.npcSpriteSet.bodySprite;
            backHairPlaceCurrent.sprite = clientData.npcSpriteSet.hairSprite;
        }
        else
        {
            switch (clientData.clientRace)
            {
                case RacesEnum.Orc:
                    positionIndexHead = Random.Range(0, OrcHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, OrcBodySprites.Length);
                    headPlaceCurrent.sprite = OrcHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlaceCurrent.sprite = OrcBodySprites[positionIndexBody];
                    backHairPlaceCurrent.sprite = OrcHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Human:
                    positionIndexHead = Random.Range(0, HumanHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, HumanBodySprites.Length);
                    headPlaceCurrent.sprite = HumanHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlaceCurrent.sprite = HumanBodySprites[positionIndexBody];
                    backHairPlaceCurrent.sprite = HumanHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Dwarf:
                    positionIndexHead = Random.Range(0, DwarfHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, DwarfBodySprites.Length);
                    headPlaceCurrent.sprite = DwarfHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlaceCurrent.sprite = DwarfBodySprites[positionIndexBody];
                    backHairPlaceCurrent.sprite = DwarfHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Halfling:
                    positionIndexHead = Random.Range(0, HalflingHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, HalflingBodySprites.Length);
                    headPlaceCurrent.sprite = HalflingHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlaceCurrent.sprite = HalflingBodySprites[positionIndexBody];
                    backHairPlaceCurrent.sprite = HalflingHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Lizard:
                    positionIndexHead = Random.Range(0, LacertanHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, LacertanBodySprites.Length);
                    headPlaceCurrent.sprite = LacertanHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlaceCurrent.sprite = LacertanBodySprites[positionIndexBody];
                    backHairPlaceCurrent.sprite = LacertanHeadSpritesSet[positionIndexHead].hairSprite;
                    break;

                case RacesEnum.Elf:
                    positionIndexHead = Random.Range(0, ElvesHeadSpritesSet.Length);
                    positionIndexBody = Random.Range(0, ElvesBodySprites.Length);
                    headPlaceCurrent.sprite = ElvesHeadSpritesSet[positionIndexHead].headSprite;
                    bodyPlaceCurrent.sprite = ElvesBodySprites[positionIndexBody];
                    backHairPlaceCurrent.sprite = ElvesHeadSpritesSet[positionIndexHead].hairSprite;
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
    private void ChooseSpriteRenderers(Client clientData)
    {
        if (clientData.clientRace == RacesEnum.Lizard || clientData.clientRace == RacesEnum.Human)
        {
            headPlaceCurrent = humanHeadPlace;
            bodyPlaceCurrent = humanBodyPlace;
            backHairPlaceCurrent = humanBackHairPlace;
        }
        else if (clientData.clientRace == RacesEnum.Orc)
        {
            headPlaceCurrent = orcHeadPlace;
            bodyPlaceCurrent = orcBodyPlace;
            backHairPlaceCurrent = orcBackHairPlace;
        }
        else if(clientData.clientRace == RacesEnum.Elf)
        {
            headPlaceCurrent = elfHeadPlace;
            bodyPlaceCurrent = elfBodyPlace;
            backHairPlaceCurrent = elfHairPlace;
        }
        else if(clientData.clientRace == RacesEnum.Lizard)
        {
            headPlaceCurrent = lacertanHeadPlace;
            bodyPlaceCurrent = lacertanBodyPlace;
            backHairPlaceCurrent = lacertanHairPlace;
        }
        else
        {
            headPlaceCurrent = lowHeadPlace;
            bodyPlaceCurrent = lowBodyPlace;
            backHairPlaceCurrent = lowBackHairPlace;
        }
    }

    public void ChangeClientEmotions(int clientEmotionsIndex)
    {
        if(currentHeadSet == null) return;
        switch (clientEmotionsIndex)
        {
            case 0:
                headPlaceCurrent.sprite = currentHeadSet.neutralHead;
                break;
            case 1:
                headPlaceCurrent.sprite = currentHeadSet.happyHead;
                break;
            case 2:
                headPlaceCurrent.sprite = currentHeadSet.sadHead;
                break;
            case 3:
                headPlaceCurrent.sprite = currentHeadSet.angryHead;
                break;
        }
    }
  }
    

