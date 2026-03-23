using UnityEngine;

public class MouseLookAround : MonoBehaviour
{
    float rotationX = 0.0f;
    float rotationY = 0.0f;

    public float sensitivity = 15.0f;

    // Update is called once per frame
    void Update()
    {
        rotationY += Input.GetAxis("Mouse X") * sensitivity;
        rotationX += Input.GetAxis("Mouse Y") * -1 * sensitivity;
        transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);

        rotationX = Mathf.Clamp(rotationX, -90f, 90f);

        transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);
    }
}
