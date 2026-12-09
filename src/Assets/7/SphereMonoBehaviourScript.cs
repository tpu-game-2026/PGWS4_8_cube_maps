using UnityEngine;

public class SphereMonoBehaviourScript : MonoBehaviour
{
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(-1f, 0, 0, ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
