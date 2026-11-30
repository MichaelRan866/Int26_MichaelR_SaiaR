using UnityEngine;

public class FreezeCam : MonoBehaviour
{
    private void OnEnable()
    {
        GameManager.menuOpen = true;
    }
    private void OnDisable()
    {
        GameManager.menuOpen = false;
    }
}
