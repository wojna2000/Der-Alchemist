using UnityEngine;

[CreateAssetMenu(fileName = "Client", menuName = "Scriptable Objects/Client")]
public class Client : ScriptableObject
{
    [Header("Informacje Ogólne")]
    public string clientName;
    public RacesEnum clientRace;
    [SerializeField] string designeNotes;

    public ClientsTag[] clientsTags;

    [Header("Grafiki klienta")]
    public NPCSpritesSet npcSpriteSet;

    [Header("Informacje o chorobie i alergiach")]
    public Illness clientIllnes;
    public Symptom[] clientSymptoms;
    public AllergyV2[] clientAllergies;

    [Header("Informacje o zarobkach z klienta")]
    public int moneyForCure;
    public int moneyForHalfCure;
    [Header("Informacje Narracyjne")]
    [SerializeField] string dialogueKnotName;

    public TextAsset[] journalNotes;


    //tworzenie wersji public do odczytu w innych skryptach
    public string DialogueKnotName => dialogueKnotName;

    private void OnEnable()
    {
        if (clientIllnes != null)
        {
            clientSymptoms = clientIllnes.illnessSymptoms;
        }
    }

}

public enum ClientsTag
{
    noneTag = 0,
    tattooTag=1
}