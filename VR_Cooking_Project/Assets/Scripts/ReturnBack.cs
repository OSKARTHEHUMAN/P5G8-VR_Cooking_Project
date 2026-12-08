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
    public GameObject originalSpot;
    public GameObject potSpot;
    public GameObject thisGameObject;
    public GameObject thisOffSet;
    public float raiseOffSet;
    public bool held = false;
    public bool return2Spot = true;
    public bool snapped = false;
    public bool pot = false;
    public float timeToReturn;
    public float currentTime;
    public string nameCollider;
    public string nameCollider2;
    public bool canReturn = true;

    public void Awake()
    {
        if (returnSpot == null)
        {
            returnSpot = originalSpot;
        }

        //thisGameObject.GetComponent<XRGrabInteractable>().selectEntered.AddListener(HeldObject);
        thisGameObject = gameObject;

    }
    public void Update()
    {
        if (pot == true && snapped == true)
        {
            thisGameObject.transform.position = potSpot.gameObject.transform.position;
            thisGameObject.transform.rotation = new Quaternion(potSpot.gameObject.transform.rotation.x, potSpot.transform.rotation.y, potSpot.gameObject.transform.rotation.z, potSpot.gameObject.transform.rotation.w);
        }
    }
    public void OnCollisionEnter(Collision collision)
    {

        if (pot == true && collision.gameObject.name == nameCollider || collision.gameObject.name == nameCollider2)
        {
            returnSpot = potSpot.gameObject;
            //thisGameObject.GetComponent<Rigidbody>().useGravity = false;
            //thisGameObject.GetComponent<BoxCollider>().enabled = false;
            //thisGameObject.GetComponent<Rigidbody>().isKinematic = true;

            snapped = true;
        }
        if (collision.gameObject.tag == "SnapSpot" && collision.gameObject.name == nameCollider && collision.gameObject.GetComponent<SnapChecker>().isSnapped == false)
        {
            returnSpot = collision.gameObject;
            thisGameObject.GetComponent<Rigidbody>().useGravity = false;
            //thisGameObject.GetComponent<BoxCollider>().enabled = false;
            thisGameObject.GetComponent<Rigidbody>().isKinematic = true;
            thisGameObject.transform.position = new Vector3(collision.gameObject.transform.position.x, collision.gameObject.transform.position.y + raiseOffSet, collision.gameObject.transform.position.z);//collision.gameObject.transform.position;
            thisGameObject.transform.rotation = new Quaternion(collision.gameObject.transform.rotation.x, thisGameObject.transform.rotation.y, collision.gameObject.transform.rotation.z, collision.gameObject.transform.rotation.w);
            snapped = true;
            Debug.Log("Touching");
            /*
            Stove stove = collision.gameObject.GetComponent<Stove>();
            iHeatable heatable = gameObject.GetComponent<iHeatable>();
            if (stove != null && heatable != null)
            {
                stove.SnapHeat(heatable);
            }*/

        }
        if (collision.gameObject.tag == "Floor")
        {
            if (canReturn)
            {
                canReturn = false;
                currentTime = 0;
                StartCoroutine(TimerForReturning());
            }

        }
        if (collision.gameObject.tag == "NotFloor")
        {
            returnSpot = originalSpot;
            //StartCoroutine(TimerForReturning());
            //returnSpot.gameObject.transform.position = new Vector3(collision.gameObject.transform.position.x, collision.gameObject.transform.position.y + raiseOffset, collision.gameObject.transform.position.z);//collision.GetContact(0).point.x,collision.GetContact(0).point.y + raiseOffset,collision.GetContact(0).point.z);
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
        /*if(return2Spot == true)
        {
            currentTime = 0;
            StartCoroutine(TimerForReturning());
        }*/


    }
    public IEnumerator TimerForReturning()
    {
  
        
            while (currentTime < timeToReturn)
            {
                currentTime += Time.deltaTime;
                yield return null;
            }
            if (returnSpot != null)
            {
                thisGameObject.transform.position = new Vector3(returnSpot.gameObject.transform.position.x, returnSpot.gameObject.transform.position.y + raiseOffSet, returnSpot.gameObject.transform.position.z);//returnSpot.transform.position;
                thisGameObject.transform.rotation = new Quaternion(returnSpot.gameObject.transform.rotation.x, thisGameObject.transform.rotation.y, returnSpot.gameObject.transform.rotation.z, returnSpot.gameObject.transform.rotation.w);
            }
            if (thisGameObject.tag == "Knife")
            {
                thisGameObject.transform.position = new Vector3(returnSpot.gameObject.transform.position.x, returnSpot.gameObject.transform.position.y, returnSpot.gameObject.transform.position.z);//returnSpot.transform.position;
                thisGameObject.transform.rotation = new Quaternion(returnSpot.gameObject.transform.rotation.x, returnSpot.transform.rotation.y, returnSpot.gameObject.transform.rotation.z, returnSpot.gameObject.transform.rotation.w);
            }

        canReturn = true;
        
    }
}
