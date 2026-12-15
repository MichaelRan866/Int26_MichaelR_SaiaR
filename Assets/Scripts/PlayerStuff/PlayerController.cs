using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public static List<PlayerItem> inventory = new List<PlayerItem>();
    public TextMeshProUGUI logTxt;
    public AudioClip addToInvSnd;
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
            LogTxt($"Added {itm.name} to Inventory");
            GameManager.PlaySnd(pc.addToInvSnd, 0.5f);
        }
        else
        {
            LogTxt("Inventory full");
        }
    }
    public static void LogTxt(string txt)
    {
        pc.logTxt.text = txt;
        pc.logTxt.gameObject.SetActive(false);
        pc.logTxt.gameObject.SetActive(true);
    }

    public static int HasItem(string name)
    {
        int count = 0;
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].name.Contains(name))
                count++;
        }
        return count;
    }
}
