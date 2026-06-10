using UnityEngine;

public class PotionObject : MonoBehaviour
{
    [SerializeField] Sprite[] potionSprites;
    SpriteRenderer potionObjectSpriteRenderer;

    public PotionHandler potionHandler;

    public int activeSpriteIndex;

    public ParticleSystem potionSteamParticleSystem;

    private void Start()
    {
        potionObjectSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }
    public void GivePotionHandler(PotionHandler newPotionHandler)
    {
        potionHandler = newPotionHandler;
    }

    public void RefreshSprite()
    {
        if (potionObjectSpriteRenderer == null)
        {
            potionObjectSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        }
        potionObjectSpriteRenderer.sprite = potionSprites[activeSpriteIndex];
    }
}
