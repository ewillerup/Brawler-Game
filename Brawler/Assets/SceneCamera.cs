using UnityEngine;

public class SceneCamera : MonoBehaviour
{
    [SerializeField] private bool hideOnPlayerJoin = true;

    public void OnPlayerJoined()
    {
        Debug.Log("hiding");
        if (hideOnPlayerJoin) gameObject.SetActive(false);
    }
}
