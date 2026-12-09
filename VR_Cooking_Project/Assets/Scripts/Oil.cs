using UnityEngine;

public class Oil : MonoBehaviour
{
    GameObject pan;
    private void Start()
    {
        pan = GameObject.Find("Pan");
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == pan)
        {
            pan.GetComponent<Pan>().AddOil();
        }
        Destroy(gameObject);
    }
}
