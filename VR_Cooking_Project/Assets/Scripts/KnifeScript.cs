using UnityEngine;
using Hanzzz.MeshSlicerFree;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class KnifeScript : MonoBehaviour
{
    MeshSlicer meshSlicer = new MeshSlicer();
    bool canSlice = true;
    public float sliceCooldown;
    public float minSize;
    public float retryDistanceModifier;
    int retryAttemps;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision should allow cutting
        if (collision.gameObject.tag == "Cuttable" && canSlice)
        {
            canSlice = false; // Makes sure you can't cut multiple times in short succession
            collision.gameObject.SetActive(false); // Deactivates the hit gameobject
            Vector3 contactPoint = collision.GetContact(0).point; // Gets the first point of contact between collisions
            (GameObject, GameObject) newMeshes = meshSlicer.Slice(collision.gameObject, (contactPoint - transform.right - transform.forward, contactPoint - transform.right + transform.forward, contactPoint + transform.right - transform.forward), null); // Slices the gameobject into two
            if (newMeshes.Item1 != null) // Makes sure the plane intersected the gameobject
            {
                //Destroy(collision.gameObject); // Old object is no longer needed
                newMeshes.Item1.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item1.GetComponent<MeshFilter>().sharedMesh; // Updates mesh colliders
                newMeshes.Item2.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item2.GetComponent<MeshFilter>().sharedMesh;

                (Vector3 boundsSize1, Vector3 scale1) = BoundsChecker(newMeshes.Item1);
                //Debug.Log(boundsSize1.x * scale1.x + " " + boundsSize1.y * scale1.y + " " + boundsSize1.z * scale1.z);
                (Vector3 boundsSize2, Vector3 scale2) = BoundsChecker(newMeshes.Item2);
                //Debug.Log(boundsSize2.x * scale2.x + " " + boundsSize2.y * scale2.y + " " + boundsSize2.z * scale2.z);

                retryAttemps = 0;
                while (boundsSize1.x * scale1.x < minSize || boundsSize1.y * scale1.y < minSize || boundsSize1.z * scale1.z < minSize)// Check if new object is too small to cut again
                {
                    if (!(boundsSize2.x * scale2.x < minSize) && !(boundsSize2.y * scale2.y < minSize) && !(boundsSize2.z * scale2.z < minSize))
                    {
                        Vector3 retryDirection = Vector3.Cross(contactPoint - transform.right - transform.forward, contactPoint - transform.right + transform.forward).normalized;
                        if (Vector3.Dot(newMeshes.Item1.transform.position - retryDirection, retryDirection) < 0)
                        {
                            retryDirection = -retryDirection;
                        }
                        MeshCombiner(newMeshes.Item1.GetComponent<MeshFilter>(), newMeshes.Item2.GetComponent<MeshFilter>(), collision.gameObject);
                        Destroy(newMeshes.Item1);
                        Destroy(newMeshes.Item2);
                        newMeshes = meshSlicer.Slice(collision.gameObject, (contactPoint - transform.right - transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1), contactPoint - transform.right + transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1), contactPoint + transform.right - transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1)), null);
                        if (newMeshes.Item1 != null)
                        {
                            retryAttemps++;
                            (boundsSize1, scale1) = BoundsChecker(newMeshes.Item1);
                            (boundsSize2, scale2) = BoundsChecker(newMeshes.Item2);
                        }
                        else
                        {
                            Debug.Log("Missed at item 1 retry");
                            break; // This might need to change
                        }
                    }
                    else
                    {
                        MeshCombiner(newMeshes.Item1.GetComponent<MeshFilter>(), newMeshes.Item2.GetComponent<MeshFilter>(), collision.gameObject);
                        Destroy(newMeshes.Item1);
                        Destroy(newMeshes.Item2);
                        Destroy(collision.gameObject.GetComponent<XRGrabInteractable>());
                        Destroy(collision.gameObject.GetComponent<Rigidbody>());
                        Destroy(collision.gameObject.GetComponent<MeshCollider>());
                        collision.gameObject.SetActive(true);
                    }
                }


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

            StartCoroutine(WaitToSlice()); // Start a cooldown
        }
    }

    IEnumerator WaitToSlice() // Slice cooldown coroutine
    {
        yield return new WaitForSeconds(sliceCooldown);
        canSlice = true;
    }


    public void MeshCombiner(MeshFilter filter1, MeshFilter filter2, GameObject gameobject)
    {
        MeshFilter[] meshArray = { filter1, filter2 };
        CombineInstance[] combinationInstance = new CombineInstance[meshArray.Length];

        for (int i = 0; i < meshArray.Length; i++)
        {
            combinationInstance[i].mesh = meshArray[i].sharedMesh;
            combinationInstance[i].transform = meshArray[i].transform.localToWorldMatrix;
            meshArray[i].gameObject.SetActive(false);
        }
        Mesh combinedMesh = new Mesh();
        combinedMesh.CombineMeshes(combinationInstance);
        gameobject.GetComponent<MeshFilter>().sharedMesh = combinedMesh;
        //gameobject.SetActive(true); // Might need to be active to slice but idk
    }

    public (Vector3, Vector3) BoundsChecker(GameObject gameobject)
    {
        Quaternion originalRot = gameobject.transform.rotation; // TEST
        gameobject.transform.rotation = Quaternion.identity; // TEST
        Vector3 boundsSize = gameobject.GetComponent<MeshFilter>().mesh.bounds.size;
        gameobject.transform.rotation = originalRot; // TEST
        Vector3 scale = gameobject.transform.localScale;
        return (boundsSize, scale);
    }
}
