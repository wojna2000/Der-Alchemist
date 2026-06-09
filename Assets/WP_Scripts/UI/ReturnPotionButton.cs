using UnityEngine;

public class ReturnPotionButton : MonoBehaviour
{
    [SerializeField] GameObject button;
    public void ObjectInTrigger(Collider2D collider)
    {
        if (collider.GetComponent<PotionObject>() != null)
        {
            button.SetActive(true);
        }
    }

    public void ObjectOutTrigger(Collider2D collider)
    {
        if (collider.GetComponent<PotionObject>() != null)
        {
            gameObject.SetActive(false);
        }
    }
}
