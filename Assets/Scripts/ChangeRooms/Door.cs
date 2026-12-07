using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public int enterRoom;
    //public Scene exitRoom;
    bool isLocked;

    public void EnterRoom()
    {
        Debug.Log("Door clicked! EnterRoom called.");
        if(!isLocked)
            SceneManager.LoadScene(enterRoom);
    }
}
