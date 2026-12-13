using UnityEngine;

public class CassetteTapePlayer : MonoBehaviour
{
    public void TryPlay()
    {
        if (PlayerController.HasItem("Tape") == 0)
            PlayerController.LogTxt("Nothing to play");
        else
            Play();
    }
    public void Play() 
    {
        
    }
}
