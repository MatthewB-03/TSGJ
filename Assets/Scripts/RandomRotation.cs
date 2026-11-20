using UnityEngine;

/// <summary>
/// Sets the object to a random rotation
/// </summary>
public class RandomRotation : MonoBehaviour
{
    [SerializeField] bool x = true;
    [SerializeField] bool y = true;
    [SerializeField] bool z = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Random.seed *= System.DateTime.Now.Millisecond;
        Vector3 rotation = transform.localEulerAngles;

        if (x)
            rotation.x = Random.Range(0, 360f);

        if (y)
            rotation.y = Random.Range(0, 360f);

        if (z)
            rotation.z = Random.Range(0, 360f);


        transform.localEulerAngles = rotation;
    }
}
