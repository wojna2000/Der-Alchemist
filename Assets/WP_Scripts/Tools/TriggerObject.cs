using UnityEngine;
using UnityEngine.Events;

public class NewMonoBehaviourScript : MonoBehaviour
{

    public UnityEvent<Collider2D> TriggerEnter;
    public UnityEvent<Collider2D> TriggerExit;

    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        TriggerEnter?.Invoke(collision);
    }

    public virtual void OnTriggerExit2D(Collider2D collision)
    {
        TriggerExit?.Invoke(collision);
    }
}
