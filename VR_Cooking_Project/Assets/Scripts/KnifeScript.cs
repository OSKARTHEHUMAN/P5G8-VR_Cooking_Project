using UnityEngine;
using Hanzzz.MeshSlicerFree;
using System.Collections;

public class KnifeScript : MonoBehaviour
{
    MeshSlicer meshSlicer = new MeshSlicer();
    bool canSlice = true;
    public float sliceCooldown;
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Colliding");
        if (collision.gameObject.tag == "Cuttable" && canSlice)
        {
            canSlice = false;
            Debug.Log("Cutting");
            collision.gameObject.SetActive(false);
            Debug.Log("Set False");
            (GameObject, GameObject) newMeshes = meshSlicer.Slice(collision.gameObject, (collision.GetContact(0).point - transform.forward - transform.up, collision.GetContact(0).point - transform.forward + transform.up, collision.GetContact(0).point + transform.forward - transform.up), null);
            Debug.Log("Cut done");
            if (newMeshes.Item1 != null)
            {
                Destroy(collision.gameObject);
                Debug.Log("Deleted");
                newMeshes.Item1.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item1.GetComponent<MeshFilter>().sharedMesh;
                Debug.Log("mesh 1 collider");
                newMeshes.Item2.GetComponent<MeshCollider>().sharedMesh = newMeshes.Item2.GetComponent<MeshFilter>().sharedMesh;
                Debug.Log("mesh 2 collider");
                newMeshes.Item1.SetActive(true);
                newMeshes.Item2.SetActive(true);
                Debug.Log(newMeshes.Item1.gameObject.name);
                Debug.Log(newMeshes.Item2.gameObject.name);
            }
            StartCoroutine(WaitToSlice());
        }
    }

    IEnumerator WaitToSlice()
    {
        yield return new WaitForSeconds(sliceCooldown);
        canSlice = true;
    } 
}
