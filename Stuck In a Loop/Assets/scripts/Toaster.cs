using UnityEngine;
using UnityEngine.InputSystem;

public class Toaster : MonoBehaviour
{
    public float reach = 5f;

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        OrderManager order = OrderManager.Instance;
        if (!order.bagelDone || order.toastDone) return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.GetComponentInParent<Toaster>() != null)
            {
                order.toastClicks++;
                if (order.toastClicks >= order.toastLevel)
                {
                    order.toastDone = true;
                    Debug.Log("toast Done!");
                }
                order.UpdateTicket();
            }
        }
    }
}