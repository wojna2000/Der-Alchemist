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
    [Header("Potion Creation Events")]
    public UnityEvent onPotionCreation;
    public UnityEvent onFirstIngredientAdded;
    public UnityEvent onSecondIngredientAdded;

    public UnityEvent onAntyAllergenAdded;

    public UnityEvent onPotionGiven;

    public UnityEvent onPotionRelease;
    public UnityEvent onPotionReturn;
    [Header("DebugEvents - zwracaj¹ String")]

    public UnityEvent<string> onDebugNeeded;

    public PotionObject potionObject;
    bool potionIn = true;
    [SerializeField] GameObject potionObjectPrefab;

    int activeSpriteIndex;

    bool potionJustCreated;
    private void Start()
    {
        handlerSpriteRenderer = GetComponent<SpriteRenderer>();
        activeSpriteIndex = 0;
        handlerSpriteRenderer.sprite = handlerSprites[activeSpriteIndex];
    }

    public void CreatPotion()
    {
        if (GameStatesManager.GameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            onDebugNeeded.Invoke("Przed rozpoczêciem wa¿enia, skoñcz dialog!");
            return;
        }
        if (currentPotion != null)
        {
            Debug.Log("There is another active potion!!!");
            onDebugNeeded.Invoke("Ju¿ zacz¹³eœ zrobiæ inn¹ miksturê!");
            return;
        }
        onPotionCreation?.Invoke();
        currentPotion = new Potion();
        currentPotion.liquidBase = defaultBase;
        currentPotion.firstIngredient = defaultIngredient;
        currentPotion.secondIngredient = defaultIngredient;
        activeSpriteIndex = 1;
        handlerSpriteRenderer.sprite = handlerSprites[activeSpriteIndex];
        Debug.Log("new potion created");
    }

    public void AddIngredient(Ingredient newIngredient)
    {
        if (GameStatesManager.GameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            onDebugNeeded.Invoke("Przed rozpoczêciem wa¿enia, skoñcz dialog!");
            return;
        }
        if (currentPotion.liquidBase == defaultBase)
        {
            Debug.Log("There is not base in potion!!!");
            onDebugNeeded.Invoke("Najpierw wybierz bazê!");
            ResourcesManager.Instance.ReturnIngredient(newIngredient);
            return;
        }
        if (!potionIn)
        {
            Debug.Log("Potion out of handller");
            onDebugNeeded.Invoke("Mikstura po za palnikiem!");
            ResourcesManager.Instance.ReturnIngredient(newIngredient);
            return;
        }
        if (currentPotion == null || (currentPotion.firstIngredient != defaultIngredient && currentPotion.secondIngredient != defaultIngredient))
        {
            Debug.Log("No potion or potion full");
            onDebugNeeded.Invoke("Brak misktury, lub misktura pe³na");
            ResourcesManager.Instance.ReturnIngredient(newIngredient);
            return;
        }

        if (currentPotion.firstIngredient == defaultIngredient )
        {
            currentPotion.firstIngredient = newIngredient;
            onFirstIngredientAdded?.Invoke();
        }
        else if ( currentPotion.secondIngredient == defaultIngredient )
        {
            currentPotion.secondIngredient = newIngredient;
            activeSpriteIndex = 3;
            handlerSpriteRenderer.sprite = handlerSprites[activeSpriteIndex];
            onSecondIngredientAdded?.Invoke();
        }
        Debug.Log("Ingredient added");
        onDebugNeeded.Invoke("Sk³adnik dodany");
    }
    public void PotionUsed()
    {
        currentPotion = null;
        handlerSpriteRenderer.sprite = handlerSprites[0];
        Debug.Log("Potion Used");
        onPotionGiven?.Invoke();
    }

    public void GivePotion()
    {
        if (GameStatesManager.GameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            onDebugNeeded.Invoke("Przed rozpoczêciem wa¿enia, skoñcz dialog!");
            return;
        }
        PotionGive.Invoke(currentPotion);
        Debug.Log("Potion Given");
        potionIn = true;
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

        AAPillObject pill = collision.GetComponent<AAPillObject>();
        if (pill != null)
        {
            GiveAntyAlergic(pill.pillIndex);
            Destroy(pill.gameObject);
            AudioManager.Instance.PlayOneShotSFX(testSound);
        }

    }

    public void GiveBaseToPotion(LiquidBase newBase)
    {
        if (GameStatesManager.GameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            onDebugNeeded.Invoke("Przed rozpoczêciem wa¿enia, skoñcz dialog!");
            return;
        }
        if (currentPotion == null)
        {
            onDebugNeeded.Invoke("Najpierw stwórz miksturê!");
            return;
        }
        if (currentPotion.liquidBase != defaultBase)
        {
            onDebugNeeded.Invoke("Ju¿ doda³eœ jedn¹ bazê!");
            return;
        }
        currentPotion.liquidBase = newBase;
        onDebugNeeded.Invoke("Dodano bazê " + newBase.baseName);
        if (potionIn) activeSpriteIndex = 2;
        handlerSpriteRenderer.sprite = handlerSprites[activeSpriteIndex];
    }

    public void GiveAntyAlergic(int index)
    {
        if (GameStatesManager.GameState != GameState.PotionMaking)
        {
            Debug.Log("Stan gry to nie jest PotionMakeing!!!");
            onDebugNeeded.Invoke("Przed rozpoczêciem wa¿enia, skoñcz dialog!");
            return;
        }
        if (currentPotion.liquidBase == defaultBase)
        {
            Debug.Log("There is not base in potion!!!");
            onDebugNeeded.Invoke("Najpierw dodaj bazê");
            return;
        }
        if (!potionIn)
        {
            Debug.Log("Potion out handler!");
            onDebugNeeded.Invoke("Mikstura po za palnikiem");
            return;

        }
        if (index > 3 || index < 1)
        {
            Debug.Log("Index of antyAllergicIngredient is wrong!!!");
            return;
        }
        if (index == 1)
        {
            currentPotion.firstAntyAllergicIngredient++;
            onDebugNeeded.Invoke("Dodano pierwszy AntyAlergen!");
        }
        else if(index == 2)
        {
            currentPotion.secondAntyAllergicIngredient++;
            onDebugNeeded.Invoke("Dodano drugi AntyAlergen!");
        }
        else if (index == 3)
        {
            currentPotion.thirdAntyAllergicIngredient++;
            onDebugNeeded.Invoke("Dodano trzeci AntyAlergen!");
        }
        onAntyAllergenAdded?.Invoke();
    }

    public void ReleasePotion()
    {
        if (!potionIn) return;
        if (currentPotion == null) return;
        potionJustCreated = true;
        GameObject gameObjectPotion = Instantiate(potionObjectPrefab);
        potionObject = gameObjectPotion.GetComponent<PotionObject>();
        gameObjectPotion.transform.position = gameObject.transform.position;
        potionObject.GivePotionHandler(this);

        potionObject.activeSpriteIndex = activeSpriteIndex;
        potionObject.RefreshSprite();
        activeSpriteIndex = 0;
        handlerSpriteRenderer.sprite = handlerSprites[activeSpriteIndex];

        potionIn = false;
        onPotionRelease?.Invoke();
    }
    public void PotionJustCreatedSwitch(bool newState)
    {
        potionJustCreated = newState; 
    }

    public void ReturnPotion()
    {
        if (potionJustCreated) return;
        activeSpriteIndex = potionObject.activeSpriteIndex;

        handlerSpriteRenderer.sprite = handlerSprites[activeSpriteIndex];

        Destroy(potionObject.gameObject);

        potionIn = true;
        onPotionReturn?.Invoke();
    }

    public void CheckClientArea(Collider2D collider, int index)
    {
        if (collider.GetComponent<PotionObject>() != null)
        {
            Destroy(collider.gameObject);
            GivePotion();
            
        }
    }

    public void ReturnPotionCheck(Collider2D collider, int index)
    {
        if (collider.gameObject.GetComponent<PotionObject>() != null)
        {
            ReturnPotion();
        }
        else return;
    }

    public void DraggingSwitch(bool newSwitch)
    {
        if (potionObject != null)
        {
           if( potionObject.GetComponent<DragableItem>() != null)
            {
                potionObject.GetComponent<DragableItem>().DraggingSwitch(newSwitch);
            }
        }
    }
}
