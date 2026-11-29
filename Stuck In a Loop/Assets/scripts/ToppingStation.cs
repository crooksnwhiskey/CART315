using UnityEngine;
using UnityEngine.InputSystem;

public class ToppingStation : MonoBehaviour
{
    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 4f))
        {
            Debug.Log(hit.collider.name);
        }
    }
}