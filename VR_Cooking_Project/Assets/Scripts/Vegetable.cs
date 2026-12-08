using UnityEngine;

public class Vegetable : MonoBehaviour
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
            pan.GetComponent<Pan>().AddVegetables();
            Destroy(gameObject);
        }
    }
}
