using UnityEngine;

public class PourableLiquid : Pourable
{
    public GameObject liquid;
    public override void Pour()
    {
        Instantiate(liquid, pourPoint.transform.position, pourPoint.transform.rotation);
    }
}
