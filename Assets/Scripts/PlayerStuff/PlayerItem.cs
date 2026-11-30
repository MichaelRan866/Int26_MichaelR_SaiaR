using UnityEngine;

public class PlayerItem : MonoBehaviour
{
    public string name;
    [TextArea(3, 5)] public string desc;
    public Texture2D icon;

    public void AddToInv()
    {
        PlayerController.AddToInv(this);
        gameObject.SetActive(false);
    }
}
