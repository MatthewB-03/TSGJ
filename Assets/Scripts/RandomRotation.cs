using UnityEngine;

/// <summary>
/// Sets the object to a random rotation
/// </summary>
public class RandomRotation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Random.seed *= System.DateTime.Now.Millisecond;
        transform.eulerAngles = new Vector3(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
    }
}
