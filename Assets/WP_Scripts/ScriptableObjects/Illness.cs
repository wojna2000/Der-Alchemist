using UnityEngine;

[CreateAssetMenu(fileName = "Illness", menuName = "Scriptable Objects/Illness")]
public class Illness : ScriptableObject
{
    public string ilnessName;


    [SerializeField, TextArea(3, 10)] string designNotes;

    public IngredientsNamesEnum[] remedyIngredients;
    public Symptom[] illnessSymptoms;
    public bool ilnessFatal;
}
