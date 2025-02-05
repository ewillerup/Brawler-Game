using UnityEngine;
using System.Collections;
using System.Linq;
using UnityEngine.InputSystem;

public class Projectile : MonoBehaviour
{
    public WeaponConfig weaponConfig;
    public GameObject playerWhoShot;
    private Vector3 startPos;
    private float distance;

    private void Awake() {
        startPos = transform.position;
    }

    private void Update() {
        transform.Translate(Vector3.forward * Time.deltaTime * weaponConfig.velocity);
        distance = Vector3.Distance(startPos, transform.position);
        if (distance > weaponConfig.range) MaxRangeReached();
    }

    private void MaxRangeReached() {
        Instantiate(weaponConfig.rangeBreakFX, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    private void DestroyOnHit() {
        GameObject hitFX = Instantiate(weaponConfig.hitBreakFX, transform.position, transform.rotation);
        // hitFX.GetComponent<ParticleSystem>().
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject == playerWhoShot) return;
        Rigidbody cc = hit.GetComponent<Collider>().attachedRigidbody;
        if (cc == null || cc.isKinematic) return;

        cc.AddForce(transform.forward * weaponConfig.hitForce, ForceMode.Impulse);
        playerWhoShot.GetComponentInParent<PlayerMovement>().ControllerVibration(0.1f, 0f, 0.3f);

        if (weaponConfig.breakOnHit) DestroyOnHit();
    }
}
