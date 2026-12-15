using UnityEngine;
using UnityEngine.Rendering;

public class RoomsManager : MonoBehaviour
{
    public static Transform curActiveRoom;
    public static RoomsManager instance;
    public AudioClip activateCamSnd;
    public GameObject staticOverlay;
    public Volume transitionVol;

    private void Start()
    {
        instance = this;
        curActiveRoom = transform.GetChild(0);
    }
    private void Update()
    {
        transitionVol.weight = Mathf.Lerp(transitionVol.weight, 0f, 3f * Time.deltaTime);
    }
    public static void ChangeRoom(string newRoom)
    {
        if (instance.transform.Find(newRoom) == null)
            return;

        curActiveRoom.gameObject.SetActive(false);
        curActiveRoom = instance.transform.Find(newRoom);
        curActiveRoom.gameObject.SetActive(true);

        instance.staticOverlay.SetActive(true);
        instance.CancelInvoke(nameof(MoveCamera));
        instance.Invoke(nameof(MoveCamera), 0.35f);
    }
    private void MoveCamera()
    {
        Transform camPos = curActiveRoom.Find("CamPos"); // every room object is assumed to have a CamPos object which will set the position and rotation of the camera
        CameraController.cam.position = camPos.position;
        CameraController.cam.rotation = Quaternion.Euler(45f, camPos.eulerAngles.y, 0f);
        CameraController.targetRotPivot = camPos.eulerAngles;

        GameManager.PlaySnd(instance.activateCamSnd, 0.5f);
        instance.transitionVol.weight = 1f;
        staticOverlay.SetActive(false);
    }
}
