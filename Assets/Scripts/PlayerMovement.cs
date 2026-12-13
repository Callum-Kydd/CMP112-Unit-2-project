using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float MovementSpeed;
    public Transform Orientation;

    float HorizontalInpit;
    float VerticalInput;
    Vector3 MoveDirection;
    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        PlayerInput();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void PlayerInput()
    {
        HorizontalInpit = Input.GetAxisRaw("Horizontal");
        VerticalInput = Input.GetAxisRaw("Vertical");
    }

    private void MovePlayer()
    {
        MoveDirection = Orientation.forward * VerticalInput + Orientation.right * HorizontalInpit; //Makes it so when u press w u go forward in the direction your looking

        rb.AddForce(MoveDirection.normalized * MovementSpeed * 10f, ForceMode.Force);
    }
}
