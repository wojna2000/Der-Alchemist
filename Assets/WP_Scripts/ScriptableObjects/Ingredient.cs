using UnityEngine;

[CreateAssetMenu(fileName = "Ingredient", menuName = "Scriptable Objects/Ingridient")]
public class Ingredient : ScriptableObject
{
    public IngredientsNamesEnum ingredientName;
    public int ingredientID => (int)ingredientName;

    public TextAsset ingredientDescription;
    [SerializeField] string designNotes;
}
