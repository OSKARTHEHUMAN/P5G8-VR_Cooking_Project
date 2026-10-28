using System.Collections;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ReturnBack : MonoBehaviour
{
    public GameObject returnSpot;
    public GameObject thisGameObject;
    public bool held = false;
    public float timeToReturn;
    public float currentTime;
    public string nameCollider;

    public void Start()
    {
        //thisGameObject = gameObject.GetComponent<GameObject>();

    }

    /*public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 6)
        {
            held = true;
        }
        
    }
    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.layer == 6)
        {
            held = false;
            StartCoroutine(TimerForReturning());
            thisGameObject.transform.position = returnSpot.transform.position;
            thisGameObject.transform.rotation = returnSpot.transform.rotation;
        }
            
        
    }*/
    public void HeldObject()
    {
        held = true;
        
    }
    public void UnHeld()
    {
        held = false;
        currentTime = 0;
        StartCoroutine(TimerForReturning());
        
    }
    public IEnumerator TimerForReturning()
    {
        
        while (currentTime < timeToReturn)
        {
            currentTime += Time.deltaTime;
            yield return null;
        }
        thisGameObject.transform.position = returnSpot.transform.position;
        thisGameObject.transform.rotation = returnSpot.transform.rotation;
        yield return null;
    }
}
