using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController cc;
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float pushPower = 4.7f;
    [SerializeField] private float gravity = -10f;

    private void Start() {
        cc = GetComponent<CharacterController>();
    }

    private Vector3 moveVector;

    public void OnMove(InputAction.CallbackContext context)
    {
        var inputValue = context.ReadValue<Vector2>();
        moveVector = new Vector3(inputValue.x * moveSpeed, 0, inputValue.y * moveSpeed);
    }

    private void Update()
    {
        if (!cc.isGrounded) { 
            moveVector.y += gravity;
        } else {
            moveVector.y = 0;
        }

        cc.Move(moveVector * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // no rigidbody
        if (body == null || body.isKinematic)
        {
            return;
        }

        // We dont want to push objects below us
        if (hit.moveDirection.y < -0.3)
        {
            return;
        }

        // Calculate push direction from move direction,
        // we only push objects to the sides never up and down
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        body.linearVelocity = pushDir * (moveSpeed * pushPower) / (body.mass * 0.05f + 1);
        // body.AddForce(pushDir * pushPower);
    }
}
