using UnityEngine;
using System.Collections.Generic;


public class FollowObject : MonoBehaviour
{
    public List<Transform> objectsToFollow = new List<Transform>();

    private void LateUpdate()
    {
        if (objectsToFollow == null || objectsToFollow.Count == 0)
            return;

        Vector3 middlePoint = Vector3.zero;
        
        // Sum up all positions
        foreach (Transform obj in objectsToFollow)
        {
            if (obj != null)
            {
                middlePoint += obj.position;
            }
        }

        // Divide by number of objects to get average position
        middlePoint /= objectsToFollow.Count;
        
        transform.position = middlePoint;
    }
}
