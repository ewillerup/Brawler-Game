using UnityEngine;

public class FollowObject : MonoBehaviour
{
    [SerializeField] private Transform objectToFollow;

    private void LateUpdate()
    {
        transform.position = objectToFollow.position;
    }
}
