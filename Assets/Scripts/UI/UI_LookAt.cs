using UnityEngine;

public class UI_LookAt : MonoBehaviour
{
    private void Update()
    {
        transform.LookAt(CameraController.cam.position);
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y + 180f, 0f);
    }
}
