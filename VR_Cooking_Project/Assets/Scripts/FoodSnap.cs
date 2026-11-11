using UnityEngine;
using System.Collections.Generic;

public class FoodSnap : MonoBehaviour
{
    [SerializeField] GameObject foodContainer;
    [SerializeField] Vector3 boxCastSize;
    [SerializeField] LayerMask foodLayer;
    float tippingAngle = 70f;
    List<GameObject> touchingFood = new List<GameObject>();
    bool isHeld;
    
    
    void OnCollisionEnter(Collision collision)
    {
        if (!isHeld) return;
        if (Vector3.Angle(Vector3.up, transform.up) > tippingAngle) return;
        if (transform.InverseTransformPoint(collision.transform.position).y < 0) return;
        if (collision.gameObject.tag=="Cuttable")
        {
            touchingFood.Add(collision.gameObject);

            Rigidbody foodRigid = collision.gameObject.GetComponent<Rigidbody>();
            if (foodRigid != null)
            {
                foodRigid.isKinematic = true;
            }

            collision.gameObject.transform.parent = foodContainer.transform;
        }
    }
    /*
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Cuttable")
        {
            Debug.Log("Removed one object");
            touchingFood.Remove(collision.gameObject);
        }
    }
    */
    void Start()
    {
        if (foodContainer == null)
        {
            Debug.LogError("Must assign food container child Object for food to be placed in");
        }
    }
    void FixedUpdate()
    {
        if (isHeld)
        {

            if (Vector3.Angle(Vector3.up,transform.up) > tippingAngle)
            {
                foreach (GameObject food in touchingFood)
                {
                    Rigidbody foodRigid = food.GetComponent<Rigidbody>();
                    if (foodRigid != null)
                    {
                        foodRigid.isKinematic = false;
                    }

                    food.transform.parent = null;


                }
                touchingFood.Clear();


            }
        }
    }

    public void OnHeld()
    {
        isHeld = true;
        touchingFood.Clear();

        Vector3 boxCastScaledSize = new Vector3(boxCastSize.x * transform.localScale.x / 2, boxCastSize.y * transform.localScale.y / 2, boxCastSize.z * transform.localScale.z / 2);
        Vector3 boxCenter = transform.position + transform.up * boxCastScaledSize.y;

        Collider[] colliderHits = Physics.OverlapBox(boxCenter, boxCastScaledSize, transform.rotation, foodLayer);
        foreach (Collider colliderHit in colliderHits)
        {
            if (colliderHit.tag == "Cuttable")
            {
                touchingFood.Add(colliderHit.gameObject);
            }
        }

        foreach (GameObject food in touchingFood)
        {
            Rigidbody foodRigid = food.GetComponent<Rigidbody>();
             if (foodRigid != null)
             {
                foodRigid.isKinematic = true;
             }
            
            food.transform.parent = foodContainer.transform;
        }
    }
    public void OnReleased()
    {
        isHeld = false;
        foreach (GameObject food in touchingFood)
        {
            Rigidbody foodRigid = food.GetComponent<Rigidbody>();
            if (foodRigid != null)
            {
                foodRigid.isKinematic = false;

            }

            food.transform.parent = null;
        }
        touchingFood.Clear();
    }

 
}
