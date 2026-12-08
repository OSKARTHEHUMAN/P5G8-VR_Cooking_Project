using UnityEngine;

public class FrozenVegetable : Pourable
{
    public GameObject[] Vegetables;
    int vegetableNumber;
    public override bool CheckPouring()
    {
        if (Vector3.Angle((-transform.right) + (-transform.forward), Vector3.up) > tippingAngle)
        {
            return true;
        }
        return false;
    }

    public override void Pour()
    {
        Instantiate(Vegetables[vegetableNumber], pourPoint.transform.position, pourPoint.transform.rotation);
        vegetableNumber++;
        if (vegetableNumber > Vegetables.Length - 1)
        {
            vegetableNumber = 0;
        }
    }
}
