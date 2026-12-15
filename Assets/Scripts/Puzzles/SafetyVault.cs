using UnityEngine;

public class SafetyVault : MonoBehaviour
{
    public PlayerItem itm;
    public GameObject fill;
    public int requiredPieces = 6;

    public void Check()
    {
        int count = 0;
        for (int i = 0; i < PlayerController.inventory.Count; i++)
        {
            if (PlayerController.inventory[i].name.Equals("Triangle Piece"))
                count++;
        }

        if (count == requiredPieces && itm.gameObject.activeInHierarchy)
        {
            PlayerController.AddToInv(itm);
            fill.SetActive(true);
            itm.gameObject.SetActive(false);
        }
        else if(count < requiredPieces)
        {
            PlayerController.LogTxt("Need more Triangle Pieces");
        }
    }
}
