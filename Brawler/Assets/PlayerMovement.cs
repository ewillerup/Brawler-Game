using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController cc;
    [SerializeField] private float playerSpeed = 2.0f;

    private void Start() {
        cc = GetComponent<CharacterController>();
    }
    
    public void OnPrimaryFire(InputAction.CallbackContext context)
    {
    }
    public void OnAim(InputAction.CallbackContext context)
    {
        var value = context.ReadValue<Vector2>();
    }

    private Vector3 moveVector;

    public void OnMove(InputAction.CallbackContext context)
    {
        var inputValue = context.ReadValue<Vector2>();
        moveVector = new Vector3(inputValue.x * playerSpeed, 0, inputValue.y * playerSpeed);
    }

    private void Update()
    {
        cc.Move(moveVector * Time.deltaTime);
    }
}
