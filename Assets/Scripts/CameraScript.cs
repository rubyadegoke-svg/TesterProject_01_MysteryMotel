using UnityEngine;

public class CameraScript : MonoBehaviour
{

    [SerializeField] private float sensX = 400f;
    [SerializeField] private float sensY = 400f;
    [SerializeField] private float xRotation;
    [SerializeField] private float yRotation;
    [SerializeField] private Transform orientation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
        
        Debug.Log(mouseX);
    }
    
}
