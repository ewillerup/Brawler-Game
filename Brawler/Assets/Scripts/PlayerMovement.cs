using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Linq;
using AlmenaraGames;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController cc;
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float pushPower = 4.7f;
    [SerializeField] private float gravity = -10f;
    // [SerializeField] private float footstepInterval = 0.4f;
    public AudioObject footsteps;


    [HideInInspector] public float facingDirection;

    private void Start() {
        cc = GetComponent<CharacterController>();
    }

    private Vector3 moveVector;
    // private bool isMoving = false;

    public void OnMove(InputAction.CallbackContext context)
    {
        var inputValue = context.ReadValue<Vector2>();
        moveVector = new Vector3(inputValue.x * moveSpeed, 0, inputValue.y * moveSpeed);
        facingDirection = Mathf.Atan2(inputValue.x, inputValue.y) * Mathf.Rad2Deg;

        if (Mathf.Atan2(inputValue.x, inputValue.y) > 0) {
            // isMoving = true;
        } else {
            // isMoving = false;
        }

        Debug.Log(inputValue);
    }

    private void Update()
    {
        // apply gravity
        if (!cc.isGrounded) { 
            moveVector.y += gravity;
        } else {
            moveVector.y = 0;
        }

        cc.Move(moveVector * Time.deltaTime);
        
        // footstep sounds
        // if (walking && cc.isGrounded && Time.time >= nextFootstepTime) {
        //     MultiAudioManager.PlayAudioObject(footsteps, transform.position);
        //     nextFootstepTime = Time.time + footstepInterval;
        // }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // no rigidbody nullref catch
        if (body == null || body.isKinematic) return;

        // We dont want to push objects below us
        if (hit.moveDirection.y < -0.3) return;

        // we only push objects to the sides never up and down
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        body.linearVelocity = pushDir * (moveSpeed * pushPower) / (body.mass * 0.05f + 1);
    }

    public void ControllerVibration(float duration, float intensityLeft, float intensityRight = -1)
    {
        if (intensityRight == -1) intensityRight = intensityLeft;
        if (Gamepad.current != null)
        {
            StartCoroutine(Vibrate(duration, intensityLeft, intensityRight));
        }
    }

    private IEnumerator Vibrate(float duration, float intensityLeft, float intensityRight)
    {
        Gamepad.current.SetMotorSpeeds(intensityLeft, intensityRight);
        yield return new WaitForSeconds(duration);
        Gamepad.current.SetMotorSpeeds(0, 0);
    }
}
