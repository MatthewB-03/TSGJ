using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    void UpdateMovement()
    {
        input = new float[2] { Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")};
        rb.AddForce((transform.right * strafeSpeed * input[0] + transform.forward * forwardSpeed * input[1]) * Time.deltaTime);
    }
    void UpdateMouse()
    {
        input = new float[2] { Input.GetAxis("Mouse X") * xSensitivity, Input.GetAxis("Mouse Y") * ySensitivity };

        if (!yInverted)
            input[1] *= -1;

        float newCamX = camera.transform.localEulerAngles.x + input[1] * Time.deltaTime;

        if (Mathf.DeltaAngle(newCamX, 0) < 60)
            camera.transform.localEulerAngles = new Vector3(newCamX, camera.transform.localEulerAngles.y, camera.transform.localEulerAngles.z);

        eulerAngles.x -= input[0] * Time.deltaTime;

        transform.localEulerAngles = eulerAngles;
    }
}
