using UnityEngine;

[CreateAssetMenu(fileName = "Symptom", menuName = "Scriptable Objects/Symptom")]
public class Symptom : ScriptableObject
{
    public string symptomName;
    public TextAsset symptomDescription;

    

    [SerializeField] string designNotes;

    public IngredientsNamesEnum[] remedyIngredients;
    public bool fatalSymptom;
}
