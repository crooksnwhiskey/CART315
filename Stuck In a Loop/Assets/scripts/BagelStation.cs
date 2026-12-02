using UnityEngine;
using UnityEngine.InputSystem;

public class BagelStation : MonoBehaviour
{
    public float reach = 4f;
    public Transform holdPoint;

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        OrderManager order = OrderManager.Instance;
        if (order.bagelDone) return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Ignore))
        {
            Bagel bagel = hit.collider.GetComponentInParent<Bagel>();
            if (bagel == null) return;

            if (bagel.type == order.wantedBagel)
            {
                order.bagelDone = true;

                GameObject held = Instantiate(bagel.gameObject, holdPoint);
                held.transform.localPosition = Vector3.zero;
                held.transform.localRotation = Quaternion.identity;
                foreach (Collider c in held.GetComponentsInChildren<Collider>()) c.enabled = false;
                order.bagelsHeld = held;

                bagel.gameObject.SetActive(false);
                order.UpdateTicket();
            }
            else
            {
                Debug.Log("Wrong bagel: " + bagel.type);
            }
        }
    }
}