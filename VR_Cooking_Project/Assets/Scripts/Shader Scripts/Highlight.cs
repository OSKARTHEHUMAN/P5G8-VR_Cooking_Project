using UnityEditor.SpeedTree.Importer;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Highlight : MonoBehaviour
{

    Transform[] children;
    [SerializeField] Material highlight;


    public void GetChildren(HoverEnterEventArgs args)
    {

        children = args.interactableObject.transform.GetComponentsInChildren<Transform>();
        foreach (Transform child in children)
        {

            if (child.gameObject.GetComponent<Renderer>() != null)
            {

                Renderer childRenderer = child.gameObject.GetComponent<Renderer>();

                Material[] newMaterials = new Material[childRenderer.materials.Length + 1];
                for (int i = 0; i < childRenderer.materials.Length; i++)
                {
                    newMaterials[i] = childRenderer.materials[i];
                }

                newMaterials[newMaterials.Length - 1] = highlight;
                child.gameObject.GetComponent<Renderer>().materials = newMaterials;

            }
            else
            {
                Debug.Log("No Renderer found on " + child.transform.gameObject.name);
            }
        }


    }

    public void ResetChildren(HoverExitEventArgs args)
    {
        children = args.interactableObject.transform.GetComponentsInChildren<Transform>();
        foreach (Transform child in children)
        {

            if (child.gameObject.GetComponent<Renderer>() != null)
            {

                Renderer childRenderer = child.gameObject.GetComponent<Renderer>();

                Material[] newMaterials = new Material[childRenderer.materials.Length - 1];
                for (int i = 0; i < childRenderer.materials.Length; i++)
                {
                    newMaterials[i] = childRenderer.materials[i];
                }

                child.gameObject.GetComponent<Renderer>().materials = newMaterials;

            }
            else
            {
                Debug.Log("No Renderer found on " + child.transform.gameObject.name);
            }
        }

    }


}
