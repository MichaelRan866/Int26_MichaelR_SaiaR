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
    public static InventoryPuzzle safePuzzle;
    public static InventoryPuzzle fileCabinetKey;
    public static InventoryPuzzle therapyRoomKey;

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
        
        onClick.Invoke();//invoke safe puzzle check //invoke file cabinet key check
    }
    public void DisplayInfo()
    {
        InventoryDisplay.inst.DisplayItmInfo(itm);
    }
    
    public void SafePuzzle()
    {
        if (safePuzzle.puzzleCanvasIsOpen)
        {
            if (itm.CompareTag("TrianglePiece"))
            {
                PlayerController.inventory.Remove(itm);
                //refresh inventoryDisplay
                safePuzzle.addPiece();
                safePuzzle.checkCanOpenPuzzle();
            }
        }
    }
    
    public void FileCabinetKey()
    {
        if (fileCabinetKey.puzzleCanvasIsOpen)
        {
            if (itm.CompareTag("FileCabinetKey"))
            {
                PlayerController.inventory.Remove(itm);
                //refresh inventoryDisplay
                fileCabinetKey.addPiece();
                fileCabinetKey.checkCanOpenPuzzle();
            }
        }
    }
    
    public void TherapyRoomKey()
    {
        if (therapyRoomKey.puzzleCanvasIsOpen)
        {
            if (itm.CompareTag("TherapyRoomKey"))
            {
                PlayerController.inventory.Remove(itm);
                //refresh inventoryDisplay
                therapyRoomKey.addPiece();
                therapyRoomKey.checkCanOpenPuzzle();
            }
        }
    }
}
