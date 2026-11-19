using UnityEngine;

public class MeshCombiner : MonoBehaviour
{
    public MeshFilter f1;
    public MeshFilter f2;
    void Start()
    {
        MeshCombine(f1, f2, gameObject);
    }

    public void MeshCombine(MeshFilter filter1, MeshFilter filter2, GameObject gameobject)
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
        gameobject.SetActive(true); // Might need to be active to slice but idk
    }
    /* OLD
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
        */
}
