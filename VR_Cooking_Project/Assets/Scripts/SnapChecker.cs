using UnityEngine;

public class SnapChecker : MonoBehaviour
{
    public bool isSnapped = false;
    public GameObject snappedObject;


    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<ReturnBack>() != null)
        {
            if (collision.gameObject.GetComponent<ReturnBack>().snapped == true && snappedObject == null)
            {
                isSnapped = true;
                snappedObject = collision.gameObject;
            }
        }
    }
    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.GetComponent<ReturnBack>() != null)
        {
            if (collision.gameObject.GetComponent<ReturnBack>().snapped == false && collision.gameObject == snappedObject)
            {
                isSnapped = false;
                snappedObject = null;
            }
        }
    }
}
