using UnityEngine;

public class Water : MonoBehaviour
{

    [SerializeField] private float waterSpeed;
    [SerializeField] private Material waterMaterial;
    [SerializeField] private Vector2 offsetVector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waterMaterial = GetComponent<Renderer>().material;
        offsetVector = waterMaterial.GetVector("_OffsetVector");

    }

    // Update is called once per frame
    void Update()
    {
        waterSpeed++;
        waterMaterial.SetVector("_OffsetVector", new Vector2(0, waterSpeed));
    }
}
