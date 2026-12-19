using UnityEngine;

public class CameraController : MonoBehaviour
{
    // reference the camera
    Camera cam;

    //track mouse input
    float mouseX;
    float mouseY;

    //track rotation
    float rotationX;
    float rotationY;

    //control sensitivity
    public float xSens;
    public float ySens;

    float multiplier = 0.01f;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get the camera, lock the cursor, and hide it
        cam = GetComponentInChildren<Camera>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //get input
        GetInput();
        //apply the rotation
        cam.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation = Quaternion.Euler(0, rotationY, 0);
    }

    void GetInput()
    {
        mouseX = Input.GetAxisRaw("Mouse X");
        mouseY = Input.GetAxisRaw("Mouse Y");

        rotationY += mouseX * xSens * multiplier;
        rotationX -= mouseY * ySens * multiplier;


        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
    }
}
