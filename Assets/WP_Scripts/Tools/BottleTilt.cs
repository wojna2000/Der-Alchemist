using UnityEngine;

public class BottleTilt : MonoBehaviour
{
    [Header("Tilt")]
    [SerializeField] private float tiltStrength = 3f;
    [SerializeField] private float maxTiltAngle = 15f;
    [SerializeField] private float tiltSpeed = 5f;

    [Header("Stabilization")]
    [SerializeField] private float stabilizationSpeed = 4f;
    [SerializeField] private float movementThreshold = 0.05f;

    private Vector3 lastPosition;
    private float currentAngle;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        Vector3 movement = transform.position - lastPosition;

        float horizontalSpeed = movement.x / Time.deltaTime;

        if (Mathf.Abs(horizontalSpeed) > movementThreshold)
        {
            // Minus sprawia, ¿e fiolka przechyla siê
            // przeciwnie do kierunku ruchu.
            float targetAngle = -horizontalSpeed * tiltStrength;

            targetAngle = Mathf.Clamp(
                targetAngle,
                -maxTiltAngle,
                maxTiltAngle
            );

            currentAngle = Mathf.Lerp(
                currentAngle,
                targetAngle,
                tiltSpeed * Time.deltaTime
            );
        }
        else
        {
            // Powolny powrót do pozycji pionowej.
            currentAngle = Mathf.Lerp(
                currentAngle,
                0f,
                stabilizationSpeed * Time.deltaTime
            );
        }

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            currentAngle
        );

        lastPosition = transform.position;
    }
}