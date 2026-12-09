using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform cameraPos;

    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        transform.position = cameraPos.position;   
    }
}
