using UnityEngine;
using System.Collections.Generic;

public class Pan : MonoBehaviour
{
    [SerializeField] float fryAmount = 2;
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

    }

}
