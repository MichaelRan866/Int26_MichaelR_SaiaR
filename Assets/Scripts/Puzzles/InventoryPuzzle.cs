using UnityEngine;

public class InventoryPuzzle : MonoBehaviour
{
    //InventorySlot triangleSlot;
    public int currentNumPieces;
    public int totalNumPieces;
    public bool puzzleCanvasIsOpen;
    private bool canOpenPuzzle;

    public Canvas puzzleCanvas;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void addPiece()
    {
        currentNumPieces++;
    }

    public void checkPuzzleCanvasIsOpen()
    {
        if (puzzleCanvas.isActiveAndEnabled)
        {
            puzzleCanvasIsOpen = true;
        }
    }

    public void checkCanOpenPuzzle()
    {
        if (currentNumPieces >= totalNumPieces)
        {
            canOpenPuzzle = true;
        }
        //change canvas image to open
    }
}
