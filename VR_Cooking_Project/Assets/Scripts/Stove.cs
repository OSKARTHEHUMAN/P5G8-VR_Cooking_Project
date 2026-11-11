using System.Collections.Generic;
using UnityEngine;

public class Stove : MonoBehaviour

{
    List<iHeatable> heatingList = new List<iHeatable>();
    [SerializeField] float heatAmount;
    [SerializeField] float maxHeat;
    [SerializeField] LayerMask checkHeat;
    /*void OnCollisionEnter(Collision collision)
    {
        iHeatable heat = collision.gameObject.GetComponent<iHeatable>();
        if (heat != null)
        {
            heatingList.Add(heat);
        }


    }/*

 /*   public void SnapHeat(iHeatable heat)
    {

        heatingList.Add(heat);
    }*/

   /* void OnCollisionExit(Collision collision)
    {
        iHeatable heat = collision.gameObject.GetComponent<iHeatable>();
        if (heat != null)
        {
            heatingList.Remove(heat);
        }
    }*/
    void FixedUpdate()
    {
        RaycastHit ray;
        if(Physics.Raycast(transform.position,transform.up, out ray, 1f, checkHeat)) {
            iHeatable heat = ray.collider.gameObject.GetComponent<iHeatable>();
            if (heat!= null)
            {
                heat.Heat(heatAmount * Time.fixedDeltaTime, maxHeat);
            }
        }
        /*
        foreach (iHeatable heat in heatingList)
        {
              heat.Heat(heatAmount * Time.fixedDeltaTime, maxHeat);
        }

    */

    }
}
