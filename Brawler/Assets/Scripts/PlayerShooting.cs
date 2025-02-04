using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public WeaponConfig weaponConfig;

    public GameObject aimLine;
    private int ammo = 1;
    private float aimAngle;

    private void Start() {
        aimLine.SetActive(false);
        ammo = weaponConfig.clipSize; // start with a full clip
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        var inputValue = context.ReadValue<Vector2>();

        if (inputValue.x != 0 && inputValue.y != 0) {
            aimAngle = Mathf.Atan2(inputValue.x, inputValue.y) * Mathf.Rad2Deg;
            transform.localRotation = Quaternion.Euler(0, aimAngle, 0);
            aimLine.SetActive(true);
        } else {
            aimLine.SetActive(false);
        }
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (ammo > 0) {
            GameObject projectile = Instantiate(weaponConfig.projectilePrefab, transform.position, Quaternion.Euler(0, aimAngle, 0));
            // projectile.GetComponent<Rigidbody>.velocity = projectile.TransformDirection(Vector3.forward * weaponConfig.velocity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
