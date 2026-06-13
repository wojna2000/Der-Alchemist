using UnityEngine;
using UnityEngine.Events;

public class NewMonoBehaviourScript : MonoBehaviour
{

    public UnityEvent<Collider2D,int> TriggerEnter;
    public UnityEvent<Collider2D,int> TriggerExit;

    public UnityEvent TriggerEnterNoValues;
    public UnityEvent TriggerExitNoValues;

    [SerializeField] int triggerIndex;

    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        TriggerEnter?.Invoke(collision, triggerIndex);
        TriggerEnterNoValues?.Invoke();
    }

    public virtual void OnTriggerExit2D(Collider2D collision)
    {
        TriggerExit?.Invoke(collision, triggerIndex);
        TriggerExitNoValues?.Invoke();
    }
}
