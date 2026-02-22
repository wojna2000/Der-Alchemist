using UnityEngine;
using UnityEngine.Events;

public class PotionHandler : MonoBehaviour
{
    
    public Potion currentPotion = null;

    public UnityEvent<Potion> PotionGive;

    public void CreatPotion()
    {
        if (currentPotion != null)
        {
            Debug.Log("There is another active potion!!!");
                return;
        }
        currentPotion = new Potion();
        Debug.Log("new potion created");
    }

    public void AddIngredient(Ingredient newIngredient)
    {
        if (currentPotion == null || (currentPotion.firstIngredient != null && currentPotion.secondIngredient != null))
        {
            Debug.Log("No potion or potion full");
            return;
        }

        if (currentPotion.firstIngredient == null )
        {
            currentPotion.firstIngredient = newIngredient;
        }
        else if ( currentPotion.secondIngredient == null )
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
