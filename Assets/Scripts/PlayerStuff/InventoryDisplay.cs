using UnityEngine;
using TMPro;

public class InventoryDisplay : MonoBehaviour
{
    public InventorySlot slotPrefab;
    private InventorySlot[] slots;
    public int slotsPerRow;
    public int columnSpacing;
    public Transform pointA;
    public Transform pointB;
    public TextMeshProUGUI itmNameDisplay;
    public TextMeshProUGUI itmDescDisplay;
    public static InventoryDisplay inst;

    private void Start()
    {
        inst = this;
        slots = new InventorySlot[PlayerController.pc.maxInvSize];

        for (int i = 0; i < slots.Length; i++) 
        {
            int row = i / slotsPerRow;

            Transform slotClone = Instantiate(slotPrefab.gameObject, transform).transform;
            slotClone.localPosition = pointA.localPosition + Vector3.right * Mathf.Lerp(0f, pointB.localPosition.x - pointA.localPosition.x, (float)(i % slotsPerRow) / (slotsPerRow - 1));
            slotClone.localPosition -= Vector3.up * row * columnSpacing;

            OnHoverAndExit onHoverAndExit = slotClone.GetComponent<OnHoverAndExit>();
            onHoverAndExit.onExit.AddListener(ClearItmInfoDisplay);
            slots[i] = slotClone.GetComponent<InventorySlot>();
        }
    }
    private void Update()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if(i < PlayerController.inventory.Count)
                slots[i].itm = PlayerController.inventory[i];
            else
                slots[i].itm = null;
        }
    }

    public void DisplayItmInfo(PlayerItem itm)
    {
        if (itm == null)
            return;

        itmNameDisplay.text = itm.name;
        itmDescDisplay.text = itm.desc;
    }
    public void ClearItmInfoDisplay()
    {
        itmNameDisplay.text = "";
        itmDescDisplay.text = "";
    }
}
