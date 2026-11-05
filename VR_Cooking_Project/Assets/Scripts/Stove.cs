using System.Collections.Generic;
using UnityEngine;

public class Stove : MonoBehaviour

{
    List<iHeatable> heatingList = new List<iHeatable>();
    [SerializeField] float heatAmount;
    [SerializeField] float maxHeat;
    void OnCollisionEnter(Collision collision)
    {
        iHeatable heat = collision.gameObject.GetComponent<iHeatable>();
        if (heat != null)
        {
            heatingList.Add(heat);
        }


    }
    void OnCollisionExit(Collision collision)
    {
        iHeatable heat = collision.gameObject.GetComponent<iHeatable>();
        if (heat != null)
        {
            heatingList.Remove(heat);
        }
    }
    void FixedUpdate()
    {
        foreach (iHeatable heat in heatingList)
        {
            heat.Heat(heatAmount * Time.fixedDeltaTime, maxHeat);
        }

    }
}
