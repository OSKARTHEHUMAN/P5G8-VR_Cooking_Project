using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Stove : MonoBehaviour

{
    List<iHeatable> heatingList = new List<iHeatable>();
    [SerializeField] float heatAmount;
    [SerializeField] float maxHeat;
    [SerializeField] LayerMask checkHeat;
    [SerializeField] float increaseHeatAmount;
    [SerializeField] private Image fillImage;
    [SerializeField] GameObject checkHeatPoint;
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
    void Start()
    {

        fillImage.fillAmount = heatAmount / maxHeat;
    }
    void FixedUpdate()
    {
        RaycastHit ray;
        if(Physics.Raycast(checkHeatPoint.transform.position,transform.up, out ray, 1f, checkHeat)) {
            iHeatable heat = ray.collider.gameObject.GetComponent<iHeatable>();
            if (heat!= null)
            {
                heat.Heat(heatAmount * Time.fixedDeltaTime, heatAmount);
            }
        }
        /*
        foreach (iHeatable heat in heatingList)
        {
              heat.Heat(heatAmount * Time.fixedDeltaTime, maxHeat);
        }

    */

    }

    public void ChangeHeat (bool directon)
    {
        if (directon)
        {
            heatAmount += increaseHeatAmount;

            if (heatAmount > maxHeat)
            {
                heatAmount = maxHeat;
            }
        }
        else
        {
            heatAmount -= increaseHeatAmount;
            
            if (heatAmount < 0f)
            {
                heatAmount = 0f;
            }

        }

        fillImage.fillAmount = heatAmount/maxHeat;
    }
}
