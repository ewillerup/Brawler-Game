using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Linq;
// using AlmenaraGames;

public class WormControl : MonoBehaviour
{
    [SerializeField] private int moveSpeed = 50000;
    
    private Rigidbody rb;
    private Vector3 moveVector;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        var inputValue = context.ReadValue<Vector2>();
        moveVector = new Vector3(inputValue.x * moveSpeed, 0, inputValue.y * moveSpeed);
        // facingDirection = Mathf.Atan2(inputValue.x, inputValue.y) * Mathf.Rad2Deg;
    }

    private void Update()
    {
        rb.AddForce(moveVector * moveSpeed * Time.deltaTime);
    }
}
