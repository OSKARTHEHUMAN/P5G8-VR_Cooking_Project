using JetBrains.Annotations;
using UnityEngine;

public class WaterFromFaucet : MonoBehaviour
{
    public GameObject water;
    public GameObject flowingSpot;
    public float flowDistanceMax;
    public GameObject container;
    public float waterScale;
    public float waterPosHeight;
    public float waterMaxHeight;
    public float currentHeight;
    public bool turnedOn;
    void Update()
    {
        if (turnedOn)
        {
            RaycastHit hit;
            Physics.Raycast(flowingSpot.transform.position, flowingSpot.transform.up, out hit, flowDistanceMax);
            if (hit.collider.gameObject == container && currentHeight <= waterMaxHeight)
            {
                //float scaledValue = (waterScale + waterPosHeight) / (waterMaxHeight);
                currentHeight += ((waterScale + waterPosHeight) / 2) / (waterMaxHeight);


                water.transform.localScale = new Vector3(water.transform.localScale.x + waterScale, water.transform.localScale.y, water.transform.localScale.z + waterScale);
                water.transform.position = new Vector3(water.transform.position.x, water.transform.position.y + waterPosHeight, water.transform.position.z);
            }
            //Debug.DrawRay(flowingSpot.transform.position, flowingSpot.transform.up, Color.red, flowDistanceMax);
        }
        
        
    }

}
