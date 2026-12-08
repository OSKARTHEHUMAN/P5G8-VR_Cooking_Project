using UnityEngine;

public class Liquid : MonoBehaviour
{
    static readonly int StartStreamID = Shader.PropertyToID("_StartStream");
    static readonly int EndStreamID = Shader.PropertyToID("_EndStream");
    static readonly int MetallicID = Shader.PropertyToID("_Metallic");
    static readonly int SmoothnessID = Shader.PropertyToID("_Smoothness");

    public bool startPour;
    public bool stopPour;
    [Range(1f, 5f)] public float pourCoefficient = 1f;

    [SerializeField] float startStream;   // 0 -> 1
    [SerializeField] float endStream;     // -1 -> 0

    Material liquidMaterial;
    float maxMetallic;
    float maxSmoothness;
    bool needsReset;

    void Awake()
    {
        liquidMaterial = GetComponent<Renderer>().material;
        maxMetallic = liquidMaterial.GetFloat(MetallicID);
        maxSmoothness = liquidMaterial.GetFloat(SmoothnessID);

        ResetStreams();
        Apply();
    }

    void Update()
    {
        if (startPour) StartPour();
        else if (stopPour) StopPour();

        Apply();
    }

    public void StartPour()
    {
        stopPour = false;

        if (needsReset)
        {
            ResetStreams();
        }

        startStream = Mathf.MoveTowards(startStream, 1f, pourCoefficient * Time.deltaTime);

        if (startStream >= 1f)
        {
            startPour = false;
        }
    }

    public void StopPour()
    {
        startPour = false;

        endStream = Mathf.MoveTowards(endStream, 0f, pourCoefficient * Time.deltaTime);

        if (endStream >= 0f)
        {
            stopPour = false;
            needsReset = true;   // next StartPour begins from a clean state
        }
    }

    void ResetStreams()
    {
        startStream = 0f;
        endStream = -1f;
        needsReset = false;
    }

    void Apply()
    {
        // Fades in while the stream starts, fades out while it ends
        float visibility = Mathf.Clamp01(startStream) * Mathf.Clamp01(-endStream);

        liquidMaterial.SetFloat(StartStreamID, startStream);
        liquidMaterial.SetFloat(EndStreamID, endStream);
        liquidMaterial.SetFloat(MetallicID, maxMetallic * visibility);
        liquidMaterial.SetFloat(SmoothnessID, maxSmoothness * visibility);
    }
}