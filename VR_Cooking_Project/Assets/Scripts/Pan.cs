using UnityEngine;
using System.Collections.Generic;

public class Pan : MonoBehaviour, iHeatable
{
    public float fryAmount = 0;
    [SerializeField] float coolOffAmount = 0.1f;
    int vegetableAmount;
    public GameObject[] prePlacedVegetables;
    public FrozenVegetable frozenVegetables;
    int oilAmount;
    int eggAmount;
    public PourableLiquid eggBottle;
    public PourableLiquid oilBottle;
    public GameObject omelet;

    List<iFryable> fryingList = new List<iFryable>();
    void OnCollisionEnter(Collision collision)
    {
        iFryable fry = collision.gameObject.GetComponent<iFryable>();
        if (fry != null)
        {
            fryingList.Add(fry);
        }


    }

    void OnCollisionExit(Collision collision)
    {
        iFryable fry = collision.gameObject.GetComponent<iFryable>();
        if (fry != null)
        {
            fryingList.Remove(fry);
        }
    }
    void FixedUpdate()
    {
        foreach (iFryable fry in fryingList)
        {
            fry.Fry(fryAmount*Time.fixedDeltaTime);
        }

        if (fryAmount > 0)
        {
            fryAmount -= coolOffAmount * Time.fixedDeltaTime;
            if (fryAmount < 0) fryAmount = 0f;
        }
    }

    public void Heat (float amount, float max)
    {
        if (fryAmount < max)
        {
            fryAmount += amount;
        }
    }

    public void AddVegetables()
    {
        vegetableAmount++;
        if (vegetableAmount % 2 == 0)
        {
            switch (vegetableAmount / 2)
            {
                case 1:
                    prePlacedVegetables[0].SetActive(true);
                    break;
                case 2:
                    prePlacedVegetables[1].SetActive(true);
                    break;
                case 3:
                    prePlacedVegetables[2].SetActive(true);
                    break;
                case 4:
                    prePlacedVegetables[3].SetActive(true);
                    break;
                case 5:
                    prePlacedVegetables[4].SetActive(true);
                    break;
                case 6:
                    prePlacedVegetables[5].SetActive(true);
                    break;
                case 7:
                    prePlacedVegetables[6].SetActive(true);
                    break;
                case 8:
                    prePlacedVegetables[7].SetActive(true);
                    break;
                case 9:
                    prePlacedVegetables[8].SetActive(true);
                    frozenVegetables.canPour = false;
                    break;
                default:
                    break;
            }
        }
        
    }

    public void AddOil()
    {
        oilAmount++;
        if (oilAmount > 6)
        {
            oilBottle.canPour = false;
        }
    }

    public void AddEgg()
    {
        eggAmount++;
        if (eggAmount > 15)
        {
            eggBottle.canPour = false;
            omelet.SetActive(true);
        }
    }
}
