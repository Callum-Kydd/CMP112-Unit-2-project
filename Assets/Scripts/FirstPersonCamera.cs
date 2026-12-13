using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    public float SensX;
    public float SensY;
    public Transform Orientation;

    float XRotation;
    float YRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false; //Makes cursor not visable and also makes it not drag out of the window while playing
    }

    private void Update()
    {
        float MouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * SensX;
        float MouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * SensY; //Gets the input in real time (Delta time) and multiplies it by the sensitivity

        XRotation = XRotation - MouseY;
        XRotation = Mathf.Clamp(XRotation, -90f, 90f); //Limits XRotation so you cant look up or down more than 90 degrees

        YRotation = YRotation + MouseX;

        transform.rotation = Quaternion.Euler(XRotation, YRotation, 0);
        Orientation.rotation = Quaternion.Euler(0, YRotation, 0);

        Debug.Log($"Mouse: {MouseX}, {MouseY}  Rotation: {XRotation}, {YRotation}");
    }
}
