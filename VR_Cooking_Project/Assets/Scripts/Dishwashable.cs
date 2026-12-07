using UnityEngine;

public class Dishwashable : MonoBehaviour
{
    GameObject dishwasher;
    private void Start()
    {
        GameObject.Find("Dishwasher");
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == dishwasher && dishwasher.GetComponent<Dishwasher>().dishwasherActive)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject == dishwasher && dishwasher.GetComponent<Dishwasher>().dishwasherActive)
        {
            Destroy(gameObject);
        }
    }
}
