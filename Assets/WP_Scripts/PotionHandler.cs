using UnityEngine;
using UnityEngine.Events;

public class PotionHandler : MonoBehaviour
{
    
    public Potion currentPotion = null;

    public UnityEvent<Potion> PotionGive;

    [SerializeField] private Ingredient defaultIngredient;

    public void CreatPotion()
    {
        if (currentPotion != null)
        {
            Debug.Log("There is another active potion!!!");
                return;
        }
        currentPotion = new Potion();
        currentPotion.firstIngredient = defaultIngredient;
        currentPotion.secondIngredient = defaultIngredient;
        Debug.Log("new potion created");
    }

    public void AddIngredient(Ingredient newIngredient)
    {
        if (currentPotion == null || (currentPotion.firstIngredient != defaultIngredient && currentPotion.secondIngredient != defaultIngredient))
        {
            Debug.Log("No potion or potion full");
            return;
        }

        if (currentPotion.firstIngredient == defaultIngredient )
        {
            currentPotion.firstIngredient = newIngredient;
        }
        else if ( currentPotion.secondIngredient == defaultIngredient )
        {
            currentPotion.secondIngredient = newIngredient;
        }
        Debug.Log("Ingredient added");
    }
    public void PotionUsed()
    {
        currentPotion = null;
        Debug.Log("Potion Used");
    }

    public void GivePotion()
    {
        PotionGive.Invoke(currentPotion);
        Debug.Log("Potion Given");
        PotionUsed();
    }
}
