using UnityEngine;
using UnityEngine.InputSystem;

public class WrapStation : MonoBehaviour
{
   

    // Update is called once per frame
    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
       OrderManager order = OrderManager.Instance;
        if (!order.toastDone) return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 5f))
        {
            if (hit.collider.gameObject != gameObject) return;

            order.wrapClicks++;
            if (order.wrapClicks >= order.wrapNeeded)
                order.wrapDone = true;

            order.UpdateTicket();
        }
    }
}
