using UnityEngine;

public class MyMonoBehaviourScript1 : MonoBehaviour
{
    [SerializeField] Material material = default!;
    [SerializeField, Range(0.0f, 100.0f)] float Amplitude = 2.0f;
    [SerializeField, Range(0.0f, 1.0f)] float Frequency = 0.1f;
    float Angle = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Angle += Time.deltaTime;

        float x = Amplitude * Mathf.Sin(2.0f * Mathf.PI * Frequency * Angle);
        Debug.Log(x);
        material.SetVector("_Probe_Centor_Bias", new Vector4(x, 0, 0));
    }
}
