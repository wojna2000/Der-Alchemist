using FMODUnity;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.Events;

public class PotionHandler : MonoBehaviour
{
    
    public Potion currentPotion = null;

    public UnityEvent<Potion> PotionGive;

    [Header("Domyœlne opcje, czyli puste")]
    [SerializeField] private Ingredient defaultIngredient;
    [SerializeField] private LiquidBase defaultBase;

    [SerializeField] Sprite[] handlerSprites;

    [SerializeField] EventReference testSound;

    SpriteRenderer handlerSpriteRenderer;

    private void Start()
    {
        handlerSpriteRenderer = GetComponent<SpriteRenderer>();
        handlerSpriteRenderer.sprite = handlerSprites[0];
    }

    public void CreatPotion()
    {
        if (GameStatesManager.gameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            return;
        }
        if (currentPotion != null)
        {
            Debug.Log("There is another active potion!!!");
                return;
        }
        currentPotion = new Potion();
        currentPotion.liquidBase = defaultBase;
        currentPotion.firstIngredient = defaultIngredient;
        currentPotion.secondIngredient = defaultIngredient;
        handlerSpriteRenderer.sprite = handlerSprites[1];
        Debug.Log("new potion created");
    }

    public void AddIngredient(Ingredient newIngredient)
    {
        if (GameStatesManager.gameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            return;
        }
        if (currentPotion.liquidBase == defaultBase)
        {
            Debug.Log("There is not base in potion!!!");
            return;
        }
        if (currentPotion == null || (currentPotion.firstIngredient != defaultIngredient && currentPotion.secondIngredient != defaultIngredient))
        {
            Debug.Log("No potion or potion full");
            return;
        }

        if (currentPotion.firstIngredient == defaultIngredient )
        {
            currentPotion.firstIngredient = newIngredient;
            handlerSpriteRenderer.sprite = handlerSprites[2];
        }
        else if ( currentPotion.secondIngredient == defaultIngredient )
        {
            currentPotion.secondIngredient = newIngredient;
            handlerSpriteRenderer.sprite = handlerSprites[3];
        }
        Debug.Log("Ingredient added");
    }
    public void PotionUsed()
    {
        currentPotion = null;
        handlerSpriteRenderer.sprite = handlerSprites[0];
        Debug.Log("Potion Used");
    }

    public void GivePotion()
    {
        if (GameStatesManager.gameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            return;
        }
        PotionGive.Invoke(currentPotion);
        Debug.Log("Potion Given");
        PotionUsed();
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("wykryto kolizje z " + collision.gameObject.name);
        if (currentPotion == null) return;
        Debug.Log(collision.gameObject.name + "dotkn¹³ gdy potion nie równa siê null");
        IngredientObject ingredientObject = collision.gameObject.GetComponent<IngredientObject>();
        if (ingredientObject != null)
        {
            AddIngredient(ingredientObject.ingredient);
            Destroy(ingredientObject.gameObject);
            AudioManager.Instance.PlayOneShotSFX(testSound);
        }
    }

    public void GiveBaseToPotion(LiquidBase newBase)
    {
        if (GameStatesManager.gameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            return;
        }
        if (currentPotion == null) return;
        currentPotion.liquidBase = newBase;
    }

    public void GiveAntyAlergic(int index)
    {
        if (GameStatesManager.gameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            return;
        }
        if (currentPotion.liquidBase == defaultBase)
        {
            Debug.Log("There is not base in potion!!!");
            return;
        }
        if (index > 3 || index < 1)
        {
            Debug.Log("Index of antyAllergicIngredient is wrong!!!");
            return;
        }
        if (index == 1)
        {
            currentPotion.firstAntyAllergicIngredient = true;
        }
        else if(index == 2)
        {
            currentPotion.secondAntyAllergicIngredient = true;
        }
        else if (index == 3)
        {
            currentPotion.thirdAntyAllergicIngredient = true;
        }
    }
}
