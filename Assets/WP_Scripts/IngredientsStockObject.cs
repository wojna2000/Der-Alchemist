using UnityEngine;

public class IngredientsStockObject : MonoBehaviour
{
    [SerializeField ]GameObject ingredientPrefab;

    public void SpawnIngredient()
    {
       GameObject newIngredient = Instantiate( ingredientPrefab );
        newIngredient.transform.position = transform.position;
    }
}
