using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public void SendInteractRay()
    {
        RaycastHit hit;
        LayerMask mask = LayerMask.GetMask("Interactable");
        if (Physics.Raycast(transform.position + new Vector3(0, 1, 0), transform.forward, out hit, 1f, mask)) {
            hit.collider.gameObject.SendMessage("OnInteract", this.gameObject, SendMessageOptions.DontRequireReceiver);
        }
    }
}
