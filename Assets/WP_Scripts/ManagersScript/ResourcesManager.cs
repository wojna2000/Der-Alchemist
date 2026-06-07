using UnityEngine;

public class ResourcesManager : MonoBehaviour
{
    public static ResourcesManager Instance;

    [SerializeField] private int playerMoneyOnStart;
    [HideInInspector] public int playerMoney;

    public IngredientStock[] ingredientStocks;
    private void Awake()
    {
       if (Instance == null)
        {
            Instance = this;
        }
       else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        playerMoney = playerMoneyOnStart;

        foreach (var stock in ingredientStocks)
        {
            stock.SetAmount();
        }
    }

    public void BuyIngredient(Ingredient ingredient)
    {
        if (ingredient.currentPrize <= playerMoney)
        {
            playerMoney -= ingredient.currentPrize;
            foreach (var stock in ingredientStocks)
            {
                if (stock.ingredient ==  ingredient)
                {
                    stock.currentStockAmount++;
                    stock.RefreshUI();
                }
            }
        }
       
    }

    public void ReturnIngredient(Ingredient ingredient)
    {
        foreach (var stock in ingredientStocks)
        {
            if (stock.ingredient == ingredient)
            {
                stock.currentStockAmount++;
                RefreshUI();
            }
        }
    }

    public void RefreshUI()
    {
        foreach(var stock in ingredientStocks)
        {
            stock.RefreshUI();
        }
    }

    public void AddMoney(int amount)
    {
        playerMoney += amount;
    }
}
