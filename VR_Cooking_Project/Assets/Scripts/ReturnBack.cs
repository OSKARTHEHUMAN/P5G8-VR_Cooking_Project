using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ReturnBack : MonoBehaviour
{
    public GameObject returnSpot;
    public GameObject potSpot;
    public GameObject thisGameObject;
    public bool held = false;
    public bool return2Spot = true;
    public bool snapped = false;
    public bool pot = false;
    public float timeToReturn;
    public float currentTime;
    public string nameCollider;

    public void Awake()
    {
        //thisGameObject.GetComponent<XRGrabInteractable>().selectEntered.AddListener(HeldObject);
        thisGameObject = gameObject;

    }
    public void Update()
    {
       if(pot == true && snapped == true)
        {
            thisGameObject.transform.position = potSpot.gameObject.transform.position;
            thisGameObject.transform.rotation = potSpot.gameObject.transform.rotation;
        }
    }

    public void OnCollisionEnter(Collision collision)
    {

        if (pot == true && collision.gameObject.name == nameCollider)
        {
            returnSpot = potSpot.gameObject;
            //thisGameObject.GetComponent<Rigidbody>().useGravity = false;
            //thisGameObject.GetComponent<BoxCollider>().enabled = false;
            //thisGameObject.GetComponent<Rigidbody>().isKinematic = true;
            
            snapped = true;
        }
        if (collision.gameObject.tag == "SnapSpot" && collision.gameObject.name == nameCollider)
            {
                returnSpot = collision.gameObject;
                thisGameObject.GetComponent<Rigidbody>().useGravity = false;
                //thisGameObject.GetComponent<BoxCollider>().enabled = false;
                thisGameObject.GetComponent<Rigidbody>().isKinematic = true;
                thisGameObject.transform.position = collision.gameObject.transform.position;
                thisGameObject.transform.rotation = collision.gameObject.transform.rotation;
                snapped = true;
                Debug.Log("Touching");
            }
            Debug.Log("Colliding");
        
    }
    public void HeldObject()
    {
        held = true;
        snapped = false;
        

    }
    public void UnHeld()
    {
        held = false;
        snapped = false;
        thisGameObject.GetComponent<Rigidbody>().useGravity = true;
        //thisGameObject.GetComponent<BoxCollider>().enabled = true;
        thisGameObject.GetComponent<Rigidbody>().isKinematic = false;
        if(return2Spot == true)
        {
            currentTime = 0;
            StartCoroutine(TimerForReturning());
        }
        
        
    }
    public IEnumerator TimerForReturning()
    {
        
        while (currentTime < timeToReturn)
        {
            currentTime += Time.deltaTime;
            yield return null;
        }
        if(returnSpot != null)
        {
            thisGameObject.transform.position = returnSpot.transform.position;
            thisGameObject.transform.rotation = returnSpot.transform.rotation;
        }
        
        yield return null;
    }
}
