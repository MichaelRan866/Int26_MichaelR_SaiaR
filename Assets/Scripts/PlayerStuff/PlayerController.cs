using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public static List<PlayerItem> inventory = new List<PlayerItem>();
    public TextMeshProUGUI logTxt;
    public int maxInvSize;
    public static PlayerController pc;

    private void Start()
    {
        inventory.Clear();
        pc = this;
    }
    public static void AddToInv(PlayerItem itm)
    {
        if (inventory.Count < pc.maxInvSize)
        {
            inventory.Add(itm);
            itm.gameObject.SetActive(false);
            pc.logTxt.text = $"Added {itm.name} to Inventory";
        }
        else
        {
            pc.logTxt.text = "Inventory full";
        }
        pc.logTxt.gameObject.SetActive(false);
        pc.logTxt.gameObject.SetActive(true);
    }
}
