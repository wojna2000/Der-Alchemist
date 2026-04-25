using UnityEngine;

[CreateAssetMenu(fileName = "Symptom", menuName = "Scriptable Objects/Symptom")]
public class Symptom : ScriptableObject
{
    public string symptomName;
    public TextAsset symptomDescription;



    [SerializeField, TextArea(3, 10)] string designNotes;

    public IngredientsNamesEnum[] remedyIngredients;
    public bool fatalSymptom;
}
