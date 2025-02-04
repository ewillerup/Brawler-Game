using UnityEngine;

public class SceneCamera : MonoBehaviour
{
    [SerializeField] private bool hideOnPlayerJoin = true;

    public void OnPlayerJoined()
    {
        if (hideOnPlayerJoin) gameObject.SetActive(false);
    }
}
