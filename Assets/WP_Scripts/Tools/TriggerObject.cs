using UnityEngine;
using UnityEngine.Events;

public class NewMonoBehaviourScript : MonoBehaviour
{

    public UnityEvent<Collider2D,int> TriggerEnter;
    public UnityEvent<Collider2D,int> TriggerExit;

    [SerializeField] int triggerIndex;

    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        TriggerEnter?.Invoke(collision, triggerIndex);
    }

    public virtual void OnTriggerExit2D(Collider2D collision)
    {
        TriggerExit?.Invoke(collision, triggerIndex);
    }
}
