using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Linq;
// using AlmenaraGames;

public class WormControl : MonoBehaviour
{
    [SerializeField] private int moveSpeed = 300;
    [SerializeField] private int tailForce = 100;
    [SerializeField] private Rigidbody head;
    [SerializeField] private Rigidbody tail;
    
    private Vector3 moveVector;
    private Vector3 tailVector;

    public void OnMove(InputAction.CallbackContext context)
    {
        var inputValue = context.ReadValue<Vector2>();
        moveVector = new Vector3(inputValue.x, 0, inputValue.y);
        // facingDirection = Mathf.Atan2(inputValue.x, inputValue.y) * Mathf.Rad2Deg;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        var inputValue = context.ReadValue<Vector2>();
        tailVector = new Vector3(inputValue.x, inputValue.y, 0);
    }

    private void Update()
    {
        head.AddForce(moveVector * moveSpeed * Time.deltaTime);
        tail.AddForce(tailVector * tailForce * Time.deltaTime);
    }
}
