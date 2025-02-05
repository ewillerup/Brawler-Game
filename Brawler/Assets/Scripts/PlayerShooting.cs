using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public WeaponConfig weaponConfig;
    private PlayerInput input;

    public GameObject aimLine;
    private int ammo = 1;
    private float aimAngle;
    private bool aiming = false;

    private void Start() {
        aimLine.SetActive(false);
        ammo = weaponConfig.clipSize; // start with a full clip

        // input = GetComponentInParent<PlayerInput>();
        // if(InputSystem.devices[0] is Keyboard) Debug.Log("keys");
        // if(InputSystem.devices[0] is Gamepad) Debug.Log("gamepad");
        // if(InputSystem.devices[0] is Mouse) Debug.Log("mnouse");
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        // if no weapon, dont aim
        if (!weaponConfig) {
            aimLine.SetActive(false);
            aiming = false;
            return;
        }

        var inputValue = context.ReadValue<Vector2>();

        if (inputValue.x != 0 && inputValue.y != 0) {
            aimAngle = Mathf.Atan2(inputValue.x, inputValue.y) * Mathf.Rad2Deg;
            transform.localRotation = Quaternion.Euler(0, aimAngle, 0);
            aimLine.SetActive(true);
            aiming = true;
        } else {
            aimLine.SetActive(false);
            aiming = false;
        }
    }

    private float shootHeight = 0.8f;

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed) {
            if (aiming) {
                if (ammo > 0) {
                    GameObject projectile = Instantiate(weaponConfig.projectilePrefab, transform.position + new Vector3(0, shootHeight, 0), Quaternion.Euler(0, aimAngle, 0));
                    Instantiate(weaponConfig.muzzleShootFX, transform.position + new Vector3(0, shootHeight, 0), Quaternion.Euler(0, aimAngle, 0));
                    projectile.GetComponent<Projectile>().weaponConfig = weaponConfig;
                    projectile.GetComponent<Projectile>().playerWhoShot = this.gameObject;
                } else {
                    // out of ammo..
                }
            } else {
                // player shot without aiming. interact with something?
                GetComponentInParent<PlayerInteract>().SendInteractRay();
            }
        }
    }
}
