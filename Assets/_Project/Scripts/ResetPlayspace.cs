using Unity.XR.CoreUtils;
using UnityEngine;

public class ResetPlayspace : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            XROrigin xr_origin = FindFirstObjectByType<XROrigin>();
            xr_origin.MoveCameraToWorldLocation(Vector3.zero);
            xr_origin.transform.position = new Vector3(xr_origin.transform.position.x, 0, xr_origin.transform.position.z);
        }
    }
}
