
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float MovementSpeed = 7f;
    public float JumpPower = 7f;
    public float MaxSpeed = 7.5f;
    public float AirControl = 0.4f;

    public Transform Orientation;

    float HorizontalInput;
    float VerticalInput;

    Vector3 MoveDirection;

    Rigidbody rb;
    bool TouchingGround;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        PlayerInput();

        MovementSpeed = Mathf.Clamp(MovementSpeed, 7f, 7.5f);

        if (!TouchingGround)
        {
            rb.linearDamping = 0f;
        }
        else
        {
            rb.linearDamping = 5f;
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
        LimitSpeed();
    }

    private void Jump()
    {
        TouchingGround = false;

        rb.AddForce(Vector3.up * JumpPower, ForceMode.Impulse);
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            TouchingGround = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            TouchingGround = false;
        }
    }

    private void PlayerInput()
    {
        HorizontalInput = Input.GetAxisRaw("Horizontal");
        VerticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && TouchingGround)
        {
            Jump();
        }
    }

    private void MovePlayer()
    {
        MoveDirection = Orientation.forward * VerticalInput +
                        Orientation.right * HorizontalInput;

        float controlMultiplier = TouchingGround ? 1f : AirControl;

        rb.AddForce(
            MoveDirection.normalized * MovementSpeed * 10f * controlMultiplier,
            ForceMode.Force
        );
    }

    private void LimitSpeed()
    {
        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        if (horizontalVelocity.magnitude > MaxSpeed)
        {
            Vector3 limitedVelocity = horizontalVelocity.normalized * MaxSpeed;

            rb.linearVelocity = new Vector3(
                limitedVelocity.x,
                rb.linearVelocity.y,
                limitedVelocity.z
            );
        }
    }
}
