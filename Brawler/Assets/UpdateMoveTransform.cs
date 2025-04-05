using UnityEngine;
using UnityEngine.Animations;

public class UpdateMoveTransform : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    [SerializeField] private bool lockRotation = true;

    private Vector3 pos;

    void Update()
    {
        pos = transform.parent.position += offset;
        transform.position = pos;
    }
}
