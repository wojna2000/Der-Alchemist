using Unity.VisualScripting;
using UnityEngine;

public class IngredientsStockObject : MonoBehaviour
{
    [SerializeField ]GameObject ingredientPrefab;

    public void SpawnIngredient()
    {
        if (StockCheck() == false)
        {
            Debug.Log("Brak sk³adnika w stocku!!!");
            return;
        }
       
        GameObject newIngredient = Instantiate(ingredientPrefab);
        newIngredient.transform.position = transform.position;
    }

    bool StockCheck()
    {
        IngredientObject ingredientObj = ingredientPrefab.GetComponent<IngredientObject>();

        foreach (var stock in ResourcesManager.Instance.ingredientStocks)
        {
            if (ingredientObj.ingredient == stock.ingredient)
            {
                if (stock.currentStockAmount > 0)
                {
                    stock.currentStockAmount--;
                    stock.RefreshUI();
                    return true;
                }
            }
        }
        return false;
    }
}
