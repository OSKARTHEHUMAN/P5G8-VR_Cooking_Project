using UnityEngine;

public class Chicken : MonoBehaviour, iFryable
{
    Renderer renderer;
    public float fryStatus;
    void Start()
    {
        renderer = GetComponent<Renderer>();
    }

    public void Fry (float amount)
    {
        fryStatus += amount;

        if (fryStatus >= 0 && fryStatus <= 100)
        {
            renderer.material.SetFloat("_Cookedness", fryStatus / 100);
        }
        else if(fryStatus > 100 && fryStatus <= 100)
        {
            renderer.material.SetFloat("_Overdoneness", (fryStatus - 100)/100);
        }
    }

    
}
