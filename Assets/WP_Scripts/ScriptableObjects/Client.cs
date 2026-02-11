using UnityEngine;

[CreateAssetMenu(fileName = "Client", menuName = "Scriptable Objects/Client")]
public class Client : ScriptableObject
{
    public string clientName;
    public RacesEnum clientRace;
    [SerializeField] string designeNotes;

    public Sprite basicClientSprite;
    public Sprite sadClientSprite;

    public Symptom[] clientSymptoms;
    public Ingredient[] allergyForIngredients;

 

}
