using UnityEngine;
using UnityEngine.InputSystem;

public class DragableItem : MonoBehaviour
{

    bool dragging = false;

    Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }
    void OnEnable()
    {
        InputManager.Instance.OnLMBClicked.action.performed += MouseClicked;
        InputManager.Instance.OnLMBClicked.action.canceled += MouseReleased;
    }

    void OnDisable()
    {
        InputManager.Instance.OnLMBClicked.action.performed -= MouseClicked;
        InputManager.Instance.OnLMBClicked.action.canceled -= MouseReleased;
    }

    void Update()
    {
        Draging();
       
    }

    void MouseClicked(InputAction.CallbackContext context)
    {
        Vector2 mousePos =
             InputManager.Instance.OnMousePos.action.ReadValue<Vector2>();

        Vector2 worldPos =
            Camera.main.ScreenToWorldPoint(mousePos);

        if (col.OverlapPoint(worldPos))
        {
            dragging = true;
        }
    }

    private void MouseReleased(InputAction.CallbackContext context)
    {
       dragging = false;
    }

    void Draging()
    {
        if (!dragging) return;
        Vector2 mousePos =
             InputManager.Instance.OnMousePos.action.ReadValue<Vector2>();

        Vector2 worldPos =
            Camera.main.ScreenToWorldPoint(mousePos);

        transform.position = worldPos;
    }

    public void DraggingSwitch(bool newSwitch)
    {
        dragging = newSwitch;
    }
}
