using UnityEngine;
using UnityEngine.InputSystem;

public class BagelStation : MonoBehaviour
{
    public float reach = 4f;
    public Transform holdPoint;   // the player's HoldPoint

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        OrderManager order = OrderManager.Instance;
        if (order.bagelDone) return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Ignore))
        {
            Bagel bagel = hit.collider.GetComponent<Bagel>();
            if (bagel == null) return;

            if (bagel.type == order.wantedBagel)
            {
                order.bagelDone = true;
                order.UpdateTicket();

                hit.collider.enabled = false;
                bagel.transform.SetParent(holdPoint);
                bagel.transform.localPosition = Vector3.zero;
                
            }
            else
            {
                Debug.Log("Wrong bagel: " + bagel.type);
            }
        }
    }
}