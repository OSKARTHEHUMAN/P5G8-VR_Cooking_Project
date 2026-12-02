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
    public float retryDistanceModifier;
    int retryAttemps;
    int cuts;
    public bool isHeld;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision should allow cutting
        if (collision.gameObject.tag == "Cuttable" && canSlice && isHeld)
        {


            canSlice = false; // Makes sure you can't cut multiple times in short succession
            collision.gameObject.SetActive(false); // Deactivates the hit gameobject
            Vector3 contactPoint = collision.GetContact(0).point; // Gets the first point of contact between collisions
            (GameObject, GameObject) newMeshes = meshSlicer.Slice(collision.gameObject, (contactPoint - transform.right - transform.forward, contactPoint - transform.right + transform.forward, contactPoint + transform.right - transform.forward), null); // Slices the gameobject into two

            Vector3 localContactPoint = transform.InverseTransformPoint(contactPoint);


            if (newMeshes.Item1 != null) // Makes sure the plane intersected the gameobject
            {
                bool continueChecking = true;
                bool turnedAround = false;
                //Check for item 1
                retryAttemps = 0;
                while (BoundsChecker(BoundsFinder(newMeshes.Item1), minSize) && continueChecking)// Check if new object is too small to cut again for item 1
                {
                    if (!BoundsChecker(BoundsFinder(newMeshes.Item2), minSize)) // Check if the other item is large enough to try cutting further into
                    {
                        Vector3 retryDirection = Vector3.Cross(contactPoint - transform.right - transform.forward, contactPoint - transform.right + transform.forward).normalized; // Find the normal dictating the direction the plane should move
                        if (Vector3.Dot(newMeshes.Item1.transform.position - retryDirection, retryDirection) < 0 && !turnedAround) // Turn the direction around if needed
                        {
                            retryDirection = -retryDirection;
                        }
                        Destroy(newMeshes.Item1); // Remove old gameobjects
                        Destroy(newMeshes.Item2);
                        // Cut again
                        newMeshes = meshSlicer.Slice(collision.gameObject, (contactPoint - transform.right - transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1), contactPoint - transform.right + transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1), contactPoint + transform.right - transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1)), null);
                        if (newMeshes.Item1 != null)
                        {
                            retryAttemps++; // Makes next plane move further
                            if (BoundsChecker(BoundsFinder(newMeshes.Item2), minSize)) // Check if the new other object is too small
                            {
                                Destroy(newMeshes.Item1); // Remove old gameobjects
                                Destroy(newMeshes.Item2);
                                collision.gameObject.tag = "Untagged"; // Remove tag so gameobject can no longer be cut
                                /*Destroy(collision.gameObject.GetComponent<XRGrabInteractable>()); // Remove physics components since object is too small
                                Destroy(collision.gameObject.GetComponent<Rigidbody>());
                                Destroy(collision.gameObject.GetComponent<MeshCollider>());*/
                                collision.gameObject.SetActive(true); // Reactivate original object
                                continueChecking = false; // No reason to check more
                                break;
                            }
                        }
                        else
                        {
                            if (!turnedAround) // Only tries turning around once to prevent infinite while loop
                            {
                                retryDirection = -retryDirection; // Turns the direction around
                                newMeshes = meshSlicer.Slice(collision.gameObject, (contactPoint - transform.right - transform.forward + retryDirection * retryDistanceModifier, contactPoint - transform.right + transform.forward + retryDirection * retryDistanceModifier, contactPoint + transform.right - transform.forward + retryDirection * retryDistanceModifier), null);
                                if (newMeshes.Item1 == null) // Check if the slice still misses
                                {
                                    continueChecking = false;// No reason to check more
                                    collision.gameObject.SetActive(true);// Reactivate original object
                                    break; 
                                }
                                else
                                {
                                    turnedAround = true; // Object can be sliced in the other direction
                                }
                            }
                            else // Prevents infinite while loop in cases where horizontal cuts could break
                            {
                                continueChecking = false;
                                collision.gameObject.SetActive(true);
                                break;
                            }
                        }
                    }
                    else // If both items are too small the original object will remain instead and physics will be removed
                    {
                        Destroy(newMeshes.Item1);
                        Destroy(newMeshes.Item2);
                        collision.gameObject.tag = "Untagged";// Remove tag so gameobject can no longer be cut
                        /*Destroy(collision.gameObject.GetComponent<XRGrabInteractable>());
                        Destroy(collision.gameObject.GetComponent<Rigidbody>());
                        Destroy(collision.gameObject.GetComponent<MeshCollider>());*/
                        collision.gameObject.SetActive(true);
                        continueChecking = false;
                    }
                }

                if (newMeshes.Item1 != null) // Prevents the knife from breaking (Might not be necessary anymore)
                {
                    //Check for item 2
                    // Code here is very similar to above so look there for comments
                    retryAttemps = 0; // Reset retries
                    while (BoundsChecker(BoundsFinder(newMeshes.Item2), minSize) && continueChecking)
                    {
                        if (!BoundsChecker(BoundsFinder(newMeshes.Item1), minSize))
                        {
                            Vector3 retryDirection = Vector3.Cross(contactPoint - transform.right - transform.forward, contactPoint - transform.right + transform.forward).normalized;
                            if (Vector3.Dot(newMeshes.Item2.transform.position - retryDirection, retryDirection) < 0)
                            {
                                retryDirection = -retryDirection;
                            }
                            Destroy(newMeshes.Item2); 
                            Destroy(newMeshes.Item1);
                            newMeshes = meshSlicer.Slice(collision.gameObject, (contactPoint - transform.right - transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1), contactPoint - transform.right + transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1), contactPoint + transform.right - transform.forward + retryDirection * retryDistanceModifier * (retryAttemps + 1)), null);
                            if (newMeshes.Item2 != null)
                            {
                                retryAttemps++;
                                if (BoundsChecker(BoundsFinder(newMeshes.Item1), minSize))
                                {
                                    Destroy(newMeshes.Item2);
                                    Destroy(newMeshes.Item1);
                                    collision.gameObject.tag = "Untagged";// Remove tag so gameobject can no longer be cut
                                    /*Destroy(collision.gameObject.GetComponent<XRGrabInteractable>());
                                    Destroy(collision.gameObject.GetComponent<Rigidbody>());
                                    Destroy(collision.gameObject.GetComponent<MeshCollider>());*/
                                    collision.gameObject.SetActive(true);
                                    continueChecking = false;
                                    break;
                                }
                            }
                            else
                            {
                                continueChecking = false;
                                collision.gameObject.SetActive(true);
                                break;
                            }
                        }
                        else
                        {
                            Destroy(newMeshes.Item2);
                            Destroy(newMeshes.Item1);
                            collision.gameObject.tag = "Untagged";// Remove tag so gameobject can no longer be cut
                            /*Destroy(collision.gameObject.GetComponent<XRGrabInteractable>());
                            Destroy(collision.gameObject.GetComponent<Rigidbody>());
                            Destroy(collision.gameObject.GetComponent<MeshCollider>());*/
                            collision.gameObject.SetActive(true);
                            continueChecking = false;
                        }
                    }
                }

                if (newMeshes.Item1 != null) // Prevents the knife from breaking (Might not be necessary anymore)
                {
                    if (!collision.gameObject.activeSelf) // Failsafe to always have an active object (Might not be needed anymore)
                    {
                        newMeshes.Item1.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item1.GetComponent<MeshFilter>().sharedMesh; // Updates mesh colliders
                        newMeshes.Item2.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item2.GetComponent<MeshFilter>().sharedMesh;
                        newMeshes.Item1.SetActive(true); // New objects are now visible
                        newMeshes.Item2.SetActive(true);
                        newMeshes.Item1.name = $"CutObject#{cuts}";
                        cuts++;
                        newMeshes.Item2.name = $"CutObject#{cuts}";
                        cuts++;
                        Destroy(collision.gameObject); // Old object is no longer needed
                    }
                }
                else
                {
                    collision.gameObject.SetActive(true); // Knife missed so old object is needed
                }
  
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

    public (Vector3, Vector3) BoundsFinder(GameObject gameobject)
    {
        Quaternion originalRot = gameobject.transform.rotation; // TEST
        gameobject.transform.rotation = Quaternion.identity; // TEST
        Vector3 boundsSize = gameobject.GetComponent<MeshFilter>().mesh.bounds.size;
        gameobject.transform.rotation = originalRot; // TEST
        Vector3 scale = gameobject.transform.localScale;
        return (boundsSize, scale);
    }

    public bool BoundsChecker((Vector3, Vector3) values, float minSize) // Returns true if object is too small
    {
        if (values.Item1.x * values.Item2.x < minSize || values.Item1.y * values.Item2.y < minSize || values.Item1.z * values.Item2.z < minSize)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ChangeHeldValue()
    {
        isHeld = !isHeld;
    }
}
