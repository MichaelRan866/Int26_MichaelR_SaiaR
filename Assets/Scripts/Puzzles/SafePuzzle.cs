using UnityEngine;

public class SafePuzzle : MonoBehaviour
{
    //InventorySlot triangleSlot;
    private int numTriangles;
    public bool puzzleIsOpen;
    public bool openSafe;

    public Canvas safeCanvas;
    void Start()
    {
        
    }

    void Update()
    {
        if (numTriangles >= 6)
        {
            openSafe = true;
        }
    }

    public void addTriangle()
    {
        numTriangles++;
    }

    public void checkPuzzleIsOpen()
    {
        if (safeCanvas.isActiveAndEnabled)
        {
            puzzleIsOpen = true;
        }
    }
}
