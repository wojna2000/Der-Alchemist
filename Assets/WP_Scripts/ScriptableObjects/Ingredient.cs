using UnityEngine;

[CreateAssetMenu(fileName = "Ingredient", menuName = "Scriptable Objects/Ingridient")]
public class Ingredient : ScriptableObject
{
    public IngredientsNamesEnum ingredientName;
    public int ingredientID => (int)ingredientName;

    public int currentPrize;

    public TextAsset ingredientDescription;
    [SerializeField, TextArea(3, 10)] string designNotes;

}
