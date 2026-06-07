using UnityEngine;

public class PotionObject : MonoBehaviour
{
    [SerializeField] Sprite[] potionSprites;

    public PotionHandler potionHandler;


    public void GivePotionHandler(PotionHandler newPotionHandler)
    {
        potionHandler = newPotionHandler;
    }
}
