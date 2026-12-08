using UnityEngine;

public class Pourable : MonoBehaviour
{
    public float tippingAngle;
    public bool isHeld;
    public bool canPour = true;
    public Transform pourPoint;
    void Update()
    {
        if (isHeld && canPour)
        {
            if (CheckPouring())
            {
                Pour();
            }
        }
    }

    public virtual bool CheckPouring()
    {
        if (Vector3.Angle(Vector3.up, transform.up) > tippingAngle)
        {
            return true;
        }
        return false;
    }

    public virtual void Pour()
    {
        // Pour
    }

    public void ChangeHeldValue()
    {
        isHeld = !isHeld;
    }

}
