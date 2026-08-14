using UnityEngine;

    public class PlayerMoveControls : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;
    private GatherInput gatherInput;
    private Rigidbody2D rigidbody2D;
    private int direction = 1;

    // Start is called before the first frame update
    void Start()
    {
        // initialization in Awake
    }

    private void Awake()
    {
        gatherInput = GetComponent<GatherInput>();
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("ValueX: " + gatherInput.valueX);
        Move();
        Flip();

        if (gatherInput.jumpInput)
        {
            Jump();
            // Optionally consume the jump input here if desired:
            // gatherInput.jumpInput = false;
        }
    }

    private void Move()
    {
        rigidbody2D.linearVelocity = new Vector2(speed * gatherInput.valueX, rigidbody2D.linearVelocity.y);
    }

    private void Flip()
    {
        if (gatherInput.valueX * direction < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
            direction *= -1;
        }
    }

    private void Jump()
    {
        // Simple jump implementation: set vertical velocity. Add grounded checks if needed.
        rigidbody2D.linearVelocity = new Vector2(rigidbody2D.linearVelocity.x, jumpForce);
    }
}
