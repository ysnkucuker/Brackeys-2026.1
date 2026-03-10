using UnityEngine;

public class SimpleMovementRB : MonoBehaviour
{
    public float moveSpeed = 6f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;
        move *= moveSpeed;

        rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
    }
}
