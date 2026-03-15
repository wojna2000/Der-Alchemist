using UnityEngine;

[CreateAssetMenu(fileName = "Ingredient", menuName = "Scriptable Objects/Ingridient")]
public class Ingredient : ScriptableObject
{
    public IngredientsNamesEnum ingredientName;
    public int ingredientID => (int)ingredientName;

    public int startingPrize;
    private int currentPrize;

    public TextAsset ingredientDescription;
    [SerializeField] string designNotes;

    private void Awake()
    {
        currentPrize = startingPrize;
    }
}
