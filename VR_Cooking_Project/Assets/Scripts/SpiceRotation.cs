using UnityEngine;
using System.Collections;


public class SpiceRotation : MonoBehaviour
{
    //public var emission = ParticleSystem.emission;
    public GameObject spiceParticleEmitter;

    public float emissionrate;
    public Transform spiceRotation;
    public float xSpice;
    public float zSpice;
    public float lowerRotBound = 70f;
    public float upperRotBound = 290f;
    [SerializeField] private ParticleSystem particleSystem;
    private bool isLidOpen = false;


    public void openLid()
    {
        if (!isLidOpen)
        {
            isLidOpen = true;

            if (particleSystem != null)
            {
                particleSystem.Play();
            }
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spiceParticleEmitter = GameObject.FindGameObjectWithTag("SpiceParticle");
        particleSystem = spiceParticleEmitter.GetComponent<ParticleSystem>();
        particleSystem.Play();

        spiceRotation = spiceParticleEmitter.transform;

        //spiceRotation.rotation = new Quaternion(xSpice, spiceRotation.rotation.y, zSpice, spiceRotation.rotation.w);
    }


    // Update is called once per frame
    void Update()
    {


        xSpice = spiceRotation.eulerAngles.x;
        zSpice = spiceRotation.eulerAngles.z;

        if ((xSpice >= lowerRotBound && xSpice <= upperRotBound) ||
            (zSpice >= lowerRotBound && zSpice <= upperRotBound))
        {
            var emission = spiceParticleEmitter.GetComponent<ParticleSystem>().emission;
            emission.enabled = true;
        }
        else
        {
            var emission = spiceParticleEmitter.GetComponent<ParticleSystem>().emission;
            emission.enabled = false;
        }

        /*private void isBetween(float f, float lower, float upper)
        {
            if (f >= lower && f <= upper || f = -lower && f >= -upper)
            {
                return true;
            }
            else
            {
                return false;
            }
        }*/
    }

}
