using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSmoothFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.3F;
    public float rotationSpeed = 5f;
    private Vector3 velocity = Vector3.zero;

    public float distance = 10f;

    Vector2 orbitAngles = new Vector2(45f, 0f);

    void LateUpdate()
    {
        ManualRotation();

        Quaternion lookRotation = Quaternion.Euler(orbitAngles);
        Vector3 lookDirection = lookRotation * Vector3.forward;
        Vector3 lookPosition = Vector3.Lerp(transform.position, target.position - lookDirection * distance, Time.deltaTime * smoothTime);
        transform.SetPositionAndRotation(lookPosition, lookRotation);
    }


    // Set orbit angles to the rotation of the mouse.
    void ManualRotation() {
        float input = Input.GetAxis("Horizontal Camera");
        const float e = 0.001f;
        if (input < -e || input > e) {
            orbitAngles.y += rotationSpeed * Time.unscaledDeltaTime * input;
        }
    }

    public float GetYDirection() {
        return orbitAngles.y;
    }
}
