using UnityEngine;

public class Egg : MonoBehaviour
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
            pan.GetComponent<Pan>().AddEgg();
        }
        Destroy(gameObject);
    }
}
