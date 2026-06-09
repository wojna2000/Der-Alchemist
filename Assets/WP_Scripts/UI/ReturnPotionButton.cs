using UnityEngine;

public class ReturnPotionButton : MonoBehaviour
{
    [SerializeField] GameObject button;

    private void Start()
    {
        button.SetActive(false);
    }
    public void ObjectInTrigger(Collider2D collider, int index)
    {
        if (collider.GetComponent<PotionObject>() != null)
        {
            button.SetActive(true);
        }
    }

    public void ObjectOutTrigger(Collider2D collider, int index)
    {
        if (collider.GetComponent<PotionObject>() != null)
        {
            button.SetActive(false);
        }
    }
}
