using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image iconImg;
    public OnHoverAndExit hoverCheck;
    public UnityEvent onClick;
    private float defaultIconScale;
    public PlayerItem itm;
    public static PlayerController pc;
    
    //puzzles
    public static SafePuzzle safe;

    private void Start()
    {
        defaultIconScale = iconImg.transform.localScale.magnitude;
    }
    private void Update()
    {
        iconImg.transform.localScale = Vector3.Lerp(iconImg.transform.localScale, Vector3.one * (hoverCheck.hovering ? defaultIconScale * 0.75f : defaultIconScale), 15f * Time.deltaTime);
        if (itm != null)
        {
            iconImg.sprite = itm.invIcon;
            iconImg.color = Color.white;
        }
        else
        {
            iconImg.color = Color.clear;
        }
        
        onClick.Invoke();//invoke safe puzzle check
    }
    public void DisplayInfo()
    {
        InventoryDisplay.inst.DisplayItmInfo(itm);
    }
    
    public void safePuzzle()
    {
        if (safe.puzzleIsOpen)
        {
            if (itm.CompareTag("TrianglePiece"))
            {
                //pc.inventory.Remove(itm);
                //refresh inventoryDisplay
                safe.addTriangle();
            }
        }
    }
}
