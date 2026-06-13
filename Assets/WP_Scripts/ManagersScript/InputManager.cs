using UnityEngine;
using UnityEngine.InputSystem;
public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    public InputActionReference OnLMBClicked;

    public InputActionReference OnMousePos;

    public InputActionReference OnTABClicked;

    public InputActionReference OnRightClicked;

    public InputActionReference OnLeftClicked;

    public InputActionReference OnLeftReleased;

    public InputActionReference OnMKEyClicked;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
}
