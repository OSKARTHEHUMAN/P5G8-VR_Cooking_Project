using UnityEngine;
using System.Collections.Generic;

public class Pan : MonoBehaviour, iHeatable
{
    public float fryAmount = 0;
    [SerializeField] float coolOffAmount = 0.1f;

    List<iFryable> fryingList = new List<iFryable>();
    void OnCollisionEnter(Collision collision)
    {
        iFryable fry = collision.gameObject.GetComponent<iFryable>();
        if (fry != null)
        {
            fryingList.Add(fry);
        }


    }
    void OnCollisionExit(Collision collision)
    {
        iFryable fry = collision.gameObject.GetComponent<iFryable>();
        if (fry != null)
        {
            fryingList.Remove(fry);
        }
    }
    void FixedUpdate()
    {
        foreach (iFryable fry in fryingList)
        {
            fry.Fry(fryAmount*Time.fixedDeltaTime);
        }

        fryAmount -= coolOffAmount * Time.fixedDeltaTime;

    }

    public void Heat (float amount, float max)
    {
        if (fryAmount < max)
        {
            fryAmount += amount;
        }
    }

}
