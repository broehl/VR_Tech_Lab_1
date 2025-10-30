using UnityEngine;
using UnityEngine.XR.Content.Interaction;

public class GameLogicUI : MonoBehaviour
{
    [SerializeField] private Transform movableObject;
    [SerializeField] private XRJoystick joystick;

    private Rigidbody rb;

    public void CreateObject(GameObject prefab)
    {
        Instantiate(prefab, Camera.main.transform.position + 2 * Camera.main.transform.forward, Quaternion.identity);
        rb = movableObject.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (movableObject != null && joystick != null)
        {
            if (rb) rb.velocity = 2 * new Vector3(joystick.value.x, 0, joystick.value.y);
            else movableObject.localPosition += 0.20f * new Vector3(joystick.value.x, 0, joystick.value.y) * Time.deltaTime;
        }
    }
}
