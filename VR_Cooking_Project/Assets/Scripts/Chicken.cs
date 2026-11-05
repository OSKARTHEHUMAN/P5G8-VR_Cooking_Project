using UnityEngine;

public class Chicken : MonoBehaviour, iFryable
{
    public float fryStatus;
    void Start()
    {
        
    }

    public void Fry (float amount)
    {
        fryStatus += amount;
    }

    
}
