using UnityEngine;

public class PlayerItem : MonoBehaviour
{
    public string name;
    [TextArea(3, 5)] public string desc;
    public Sprite icon;
    public Sprite invIcon;

    public void AddToInv()
    {
        PlayerController.AddToInv(this);
    }
}
