using UnityEngine;

public class MeshCombiner : MonoBehaviour
{
    void Start()
    {
        Debug.Log("start");
        MeshFilter[] meshArray = GetComponentsInChildren<MeshFilter>();
        CombineInstance[] combinationInstance = new CombineInstance[meshArray.Length];

        for (int i = 0; i < meshArray.Length; i++)
        {
            combinationInstance[i].mesh = meshArray[i].sharedMesh;
            combinationInstance[i].transform = meshArray[i].transform.localToWorldMatrix;
            meshArray[i].gameObject.SetActive(false);
        }
        Mesh combinedMesh = new Mesh();
        combinedMesh.CombineMeshes(combinationInstance);
        MeshFilter mainMeshFilter = (MeshFilter)gameObject.AddComponent(typeof(MeshFilter));
        mainMeshFilter.sharedMesh = combinedMesh;
        Debug.Log("slut");
    }
}
