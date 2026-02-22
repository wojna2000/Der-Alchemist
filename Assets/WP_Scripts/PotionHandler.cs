using UnityEngine;
using UnityEngine.Events;

public class PotionHandler : MonoBehaviour
{
    
    public Potion currentPotion = null;

    public UnityEvent<Potion> PotionGive;

    public void CreatPotion()
    {
        currentPotion = new Potion();
    }

    public void AddIngredient(Ingredient newIngredient)
    {
        if (currentPotion == null || (currentPotion.firstIngredient != null && currentPotion.secondIngredient != null )) return;

        if (currentPotion.firstIngredient == null )
        {
            currentPotion.firstIngredient = newIngredient;
        }
        else if ( currentPotion.secondIngredient == null )
        {
            currentPotion.secondIngredient = newIngredient;
        }
    }
    public void PotionUsed()
    {
        currentPotion = null;
    }

    public void GivePotion()
    {
        PotionGive.Invoke(currentPotion);
        PotionUsed();
    }
}
