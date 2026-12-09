using UnityEngine;

public class Faucet : MonoBehaviour
{
    public WaterFromFaucet waterFaucet;
    public float tippingAngle;
    public Liquid waterVisual;
    private void Update()
    {
        if (Vector3.Angle(Vector3.up, transform.forward) > tippingAngle)
        {
            if (!waterFaucet.turnedOn)
            {
                waterFaucet.turnedOn = true;
                waterVisual.startPour = true;
            }
        }
        else
        {
            if (waterFaucet.turnedOn)
            {
                waterFaucet.turnedOn = false;
                waterVisual.stopPour = true;
            }
        }
    }
}
