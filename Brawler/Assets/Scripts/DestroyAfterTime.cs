using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    [SerializeField] private float time = 1f;

    private void Awake() {
        Invoke("DestroyMe", time);
    }

    private void DestroyMe() {
        Destroy(gameObject);
    }
}
