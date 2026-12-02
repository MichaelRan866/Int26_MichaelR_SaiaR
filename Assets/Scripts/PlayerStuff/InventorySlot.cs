using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image iconImg;
    public OnHoverAndExit hoverCheck;
    private float defaultIconScale;
    public PlayerItem itm;

    private void Start()
    {
        defaultIconScale = iconImg.transform.localScale.magnitude;
    }
    private void Update()
    {
        iconImg.transform.localScale = Vector3.Lerp(iconImg.transform.localScale, Vector3.one * (hoverCheck.hovering ? defaultIconScale * 0.75f : defaultIconScale), 15f * Time.deltaTime);
        if (itm != null)
        {
            iconImg.sprite = itm.icon;
            iconImg.color = Color.white;
        }
        else
        {
            iconImg.color = Color.clear;
        }
    }
    public void DisplayInfo()
    {
        InventoryDisplay.inst.DisplayItmInfo(itm);
    }
}
