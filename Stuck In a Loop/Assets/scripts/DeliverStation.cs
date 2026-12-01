using UnityEngine;
using UnityEngine.InputSystem;

public class DeliverStation : MonoBehaviour
{
    public bool isTrash;

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 5f))
        {
            if (hit.collider.gameObject != gameObject) return;

            if (isTrash) OrderManager.Instance.Trash();
            else OrderManager.Instance.Deliver();
        }
    }
}
