using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Player movement & looking controls
/// </summary>
public class PlayerControls : MonoBehaviour
{
    Transform camera;
    float[] input = new float[2];

    [Header("Mouse")]
    public bool yInverted = false;
    public float ySensitivity = 100;
    public float xSensitivity = 100;

    [Header("Speed")]
    public float forwardSpeed = 100;
    public float strafeSpeed = 100;

    Rigidbody2D rb;
    Vector3 eulerAngles = new Vector3(0f, 90f, 90f);

    // Start is called before the first frame update
    void Start()
    {
        camera = transform.GetChild(0);
        rb = GetComponent<Rigidbody2D>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMovement();
        UpdateMouse();
    }

    // Updates movement controls
    void UpdateMovement()
    {
        input = new float[2] { Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")};

        // Move in the right & forward directions
        rb.AddForce((transform.right * strafeSpeed * input[0] + transform.forward * forwardSpeed * input[1]) * Time.deltaTime);
    }

    // Updates mouse controls
    void UpdateMouse()
    {
        input = new float[2] { Input.GetAxis("Mouse X") * xSensitivity, Input.GetAxis("Mouse Y") * ySensitivity };

        if (!yInverted)
            input[1] *= -1;

        // Look up & down, lock between -60 & 60
        float newCamX = camera.transform.localEulerAngles.x + input[1] * Time.deltaTime;

        if (Mathf.DeltaAngle(newCamX, 0) < 60)
            camera.transform.localEulerAngles = new Vector3(newCamX, camera.transform.localEulerAngles.y, camera.transform.localEulerAngles.z);

        // Look left & right
        eulerAngles.x -= input[0] * Time.deltaTime;

        transform.localEulerAngles = eulerAngles;
    }
}
