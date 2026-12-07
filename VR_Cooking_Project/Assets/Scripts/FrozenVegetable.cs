using UnityEngine;

public class FrozenVegetable : Pourable
{
    public GameObject[] Vegetables;
    public override bool CheckPouring()
    {
        // Only pour one way
        return true;
    }

    public override void Pour()
    {
        // instantiate vegetables
    }
}
