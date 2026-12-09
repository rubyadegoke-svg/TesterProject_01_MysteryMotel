using UnityEngine;

public class MovementScript : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float speed = 64f;
    [SerializeField] private Vector3 moveDirection;
    [SerializeField] private Transform orientation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float Hmove = Input.GetAxis("Horizontal");
        float Vmove = Input.GetAxis("Vertical");
        moveDirection = orientation.forward * Vmove + orientation.right * Hmove;
        rb.AddForce(moveDirection.normalized * speed, ForceMode.Force);
    }
}
