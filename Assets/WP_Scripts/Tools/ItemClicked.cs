using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ItemClicked : MonoBehaviour
{
    Collider2D col;

   public UnityEvent OnObjectClicked;

    private void Start()
    {
        col = GetComponent<Collider2D>();
        if(col == null )
        {
            Debug.LogError(gameObject.name + " Obiekt ma funkcje klikania na siebie, a nie posiada collidera!!!");
        }
    }
    private void OnEnable()
    {
        InputManager.Instance.OnLMBClicked.action.performed += MouseClicked;
    }

    private void OnDisable()
    {
        InputManager.Instance.OnLMBClicked.action.performed -= MouseClicked;
    }
    void MouseClicked(InputAction.CallbackContext context)
    {
        Vector2 mousePos =
             InputManager.Instance.OnMousePos.action.ReadValue<Vector2>();

        Vector2 worldPos =
            Camera.main.ScreenToWorldPoint(mousePos);

        if (col.OverlapPoint(worldPos))
        {
            OnObjectClicked.Invoke();
        }
    }
}
