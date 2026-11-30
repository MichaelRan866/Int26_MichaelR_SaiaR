using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public static List<PlayerItem> inventory = new List<PlayerItem>();
    public TextMeshProUGUI _logTxt;
    private static TextMeshProUGUI logTxt;

    private void Start()
    {
        logTxt = _logTxt;
    }
    public static void AddToInv(PlayerItem itm)
    {
        inventory.Add(itm);
        logTxt.text = $"Added {itm.name} to inventory";
        logTxt.gameObject.SetActive(false);
        logTxt.gameObject.SetActive(true);
    }
}
