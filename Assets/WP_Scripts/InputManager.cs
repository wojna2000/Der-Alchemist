using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;
  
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
