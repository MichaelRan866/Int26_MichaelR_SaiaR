using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour
{
    
    public string desc;
    public UnityEvent onClick;
    int count;
    private GameObject clickPrompt;

    public Player player;
    
    void Start()
    {
        
    }
    
    void Update()
    {
        onClick.Invoke();
        
    }

    public void AddToInv()
    {
        player.inventory.Add(this);
        gameObject.SetActive(false);
    }
    
}
