using UnityEngine;

public class RotateConstant : MonoBehaviour
{
    [SerializeField] private float speed;

    void Update()
    {
        transform.Rotate(Vector3.up * speed * Time.deltaTime);
    }  
}
