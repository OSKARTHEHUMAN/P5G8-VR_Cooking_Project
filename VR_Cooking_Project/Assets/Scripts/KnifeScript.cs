using Hanzzz.MeshSlicerFree;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;

public class KnifeScript : MonoBehaviour
{
    MeshSlicer meshSlicer = new MeshSlicer();
    public bool canSlice = true;
    public float sliceCooldown;
    public float minSize;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision should allow cutting
        if (collision.gameObject.tag == "Cuttable" && canSlice)
        {


            canSlice = false; // Makes sure you can't cut multiple times in short succession
            collision.gameObject.SetActive(false); // Deactivates the hit gameobject
            Vector3 contactPoint = collision.GetContact(0).point; // Gets the first point of contact between collisions
            (GameObject, GameObject) newMeshes = meshSlicer.Slice(collision.gameObject, (contactPoint - transform.right - transform.forward, contactPoint - transform.right + transform.forward, contactPoint + transform.right - transform.forward), null); // Slices the gameobject into two

            Vector3 localContactPoint = transform.InverseTransformPoint(contactPoint);


            if (newMeshes.Item1 != null) // Makes sure the plane intersected the gameobject
            {
                Destroy(collision.gameObject); // Old object is no longer needed
                newMeshes.Item1.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item1.GetComponent<MeshFilter>().sharedMesh; // Updates mesh colliders
                newMeshes.Item2.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item2.GetComponent<MeshFilter>().sharedMesh;
                Quaternion originalRot1 = newMeshes.Item1.transform.rotation; // TEST
                newMeshes.Item1.transform.rotation = Quaternion.identity; // TEST
                Vector3 boundsSize1 = newMeshes.Item1.GetComponent<MeshFilter>().mesh.bounds.size; // Find bound sizes
                newMeshes.Item1.transform.rotation = originalRot1; // TEST
                Vector3 scale1 = newMeshes.Item1.transform.localScale; // Find scale
                Debug.Log(boundsSize1.x * scale1.x + " " + boundsSize1.y * scale1.y + " " + boundsSize1.z * scale1.z);
                if (boundsSize1.x * scale1.x < minSize || boundsSize1.y * scale1.y < minSize || boundsSize1.z * scale1.z < minSize) // Check if new object is too small to cut again
                {
                    Destroy(newMeshes.Item1.GetComponent<XRGrabInteractable>());
                    Destroy(newMeshes.Item1.GetComponent<Rigidbody>());
                    Destroy(newMeshes.Item1.GetComponent<MeshCollider>());
                }
                Quaternion originalRot2 = newMeshes.Item1.transform.rotation; // TEST
                newMeshes.Item2.transform.rotation = Quaternion.identity; // TEST
                Vector3 boundsSize2 = newMeshes.Item2.GetComponent<MeshFilter>().mesh.bounds.size;
                newMeshes.Item2.transform.rotation = originalRot2; // TEST
                Vector3 scale2 = newMeshes.Item2.transform.localScale;
                Debug.Log(boundsSize2.x * scale2.x + " " + boundsSize2.y * scale2.y + " " + boundsSize2.z * scale2.z);
                if (boundsSize2.x * scale2.x < minSize || boundsSize2.y * scale2.y < minSize || boundsSize2.z * scale2.z < minSize)
                {
                    Destroy(newMeshes.Item2.GetComponent<XRGrabInteractable>());
                    Destroy(newMeshes.Item2.GetComponent<Rigidbody>());
                    Destroy(newMeshes.Item2.GetComponent<MeshCollider>());
                }
                newMeshes.Item1.SetActive(true); // New objects are now visible
                newMeshes.Item2.SetActive(true); // MAYBE MOVE BACK UP AFTER TEST
            }
            else
            {
                collision.gameObject.SetActive(true); // No new objects were made so the old one becomes visible again
            }

            StartCoroutine(WaitToSlice(contactPoint, localContactPoint)); // Start a cooldown
        }
    }

    IEnumerator WaitToSlice(Vector3 globalContact,Vector3 localContact) // Slice cooldown coroutine
    {

        yield return new WaitForSeconds(sliceCooldown);
        while (transform.TransformPoint(localContact).y < globalContact.y)
        {
            yield return null;
        }
        Debug.Log("Knive active");

        canSlice = true;
    } 
}
