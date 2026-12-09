using UnityEngine;

public class Pourable : MonoBehaviour
{
    public float tippingAngle;
    public bool isHeld;
    public bool canPour = true;
    public Transform pourPoint;
    public float timeSpentPouring;
    float pourCooldown = 0.5f;
    void Update()
    {
        if (isHeld && canPour)
        {
            if (CheckPouring())
            {
                if (timeSpentPouring >= pourCooldown)
                {
                    Pour();
                    timeSpentPouring = 0f;
                }
                else
                {
                    timeSpentPouring += Time.deltaTime;
                }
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
