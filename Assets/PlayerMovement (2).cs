using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 playerVelocity; //player's current velocity
    private bool isGrounded;
    public float speed = 5f; //player's speed settable in editor (base is 5f as of 26.03)
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isGrounded = controller.isGrounded;
    }


    // playerinput > inputcontroller > playermovement (processmove) > boom, player moves
    // ^ hierarchy of scripts
    public void ProcessMove(Vector2 input) 
    { 
        Vector3 moveDirection = Vector3.zero;

        moveDirection.x = input.x;
        moveDirection.z = input.y;

        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);

        playerVelocity.y += gravity * Time.deltaTime; 

        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -9.81f;
        }

        controller.Move(playerVelocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
    }
}
