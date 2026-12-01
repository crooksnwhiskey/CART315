using UnityEngine;
using UnityEngine.InputSystem;

public class ToppingStation : MonoBehaviour
{
    public toppingType type;

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        OrderManager order = OrderManager.Instance;
        if (!order.toastDone) return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 5f))
        {
            if (hit.collider.gameObject != gameObject) return;

            if (order.addedToppings.Contains(type))
                order.addedToppings.Remove(type);
            else
                order.addedToppings.Add(type);

            order.UpdateTicket();
        }
    }
}

//s