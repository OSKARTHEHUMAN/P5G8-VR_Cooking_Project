using UnityEngine;

public class FrozenVegetable : Pourable
{
    public GameObject[] Vegetables;
    int vegetableNumber;
    public override bool CheckPouring()
    {
        // Only pour one way
        return true;
    }

    public override void Pour()
    {
        Instantiate(Vegetables[vegetableNumber], pourPoint.transform.position, pourPoint.transform.rotation);
        vegetableNumber++;
        // instantiate vegetables
    }
}
