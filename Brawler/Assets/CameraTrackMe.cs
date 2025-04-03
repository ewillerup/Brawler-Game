using UnityEngine;
using System.Collections.Generic;

public class CameraTrackMe : MonoBehaviour
{
    private void OnEnable()
    {
        FollowObject camTrack = FindAnyObjectByType<FollowObject>();
        camTrack.objectsToFollow.Add(transform);
    }
}
