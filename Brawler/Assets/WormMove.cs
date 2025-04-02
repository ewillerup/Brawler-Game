using UnityEngine;

public class WormMove : MonoBehaviour
{
    private int multiplier = 200000;

    private void Update()
    {
        if (Input.GetKey(KeyCode.I)) {
            GetComponent<Rigidbody>().AddForce(Vector3.forward * multiplier * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.K)) {
            GetComponent<Rigidbody>().AddForce(Vector3.back * multiplier * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.L)) {
            GetComponent<Rigidbody>().AddForce(Vector3.right * multiplier * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.J)) {
            GetComponent<Rigidbody>().AddForce(Vector3.left * multiplier * Time.deltaTime);
        }
    }
}
