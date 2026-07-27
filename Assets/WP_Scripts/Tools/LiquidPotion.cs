using UnityEngine;
using UnityEngine.Events;

public class LiquidPotion : MonoBehaviour
{
    public float liquidAmount = 0;

    [Header("fluid penalties")]
    [SerializeField] float smallPouring;
    [SerializeField] float midPouring;
    [SerializeField] float largePouring;
    [Header("angles to activate")]
    [SerializeField] float smallPouringAngle;
    [SerializeField] float midPouringAngle;
    [SerializeField] float largePouringAngle;

    [SerializeField] GameObject potionObject;

    public UnityEvent<float> onLiquidAmountChange;

    private void Start()
    {
        if (potionObject == null)
        {
            potionObject = gameObject;
        }
        onLiquidAmountChange.Invoke(liquidAmount);
    }

    private void Update()
    {
        if (liquidAmount <= 0)
        {
            liquidAmount = 0;
            onLiquidAmountChange.Invoke(liquidAmount);
            return;
        }
        LiquidPouring();
    }

    void LiquidPouring()
    {
        float angle = Mathf.Abs(
       Mathf.DeltaAngle(0f, potionObject.transform.eulerAngles.z)
   );

        if (angle >= largePouringAngle)
        {
            liquidAmount -= largePouring * Time.deltaTime;
        }
        else if (angle >= midPouringAngle)
        {
            liquidAmount -= midPouring * Time.deltaTime;
        }
        else if (angle >= smallPouringAngle)
        {
            liquidAmount -= smallPouring * Time.deltaTime;
        }

        onLiquidAmountChange.Invoke(liquidAmount);
    }
}
