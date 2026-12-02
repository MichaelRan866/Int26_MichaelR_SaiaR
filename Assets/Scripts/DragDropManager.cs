using UnityEngine;
using System.Collections.Generic;

public class DragDropManager : MonoBehaviour
{
    bool isDragging = false;
    public List<Item> slots = new List<Item>();
    void Start()
    {
        
    }

    
    void Update()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            //if mouse is in position + size
                //if mouseClickStart
                    //if isFilled
                        //isFilled = false
            //on mouseClickEnd (when player lets go
            //for (int j = 0; j < slots.count; i++)
                //if (slots[i].position is in slots[j].snapArea)
                    //if(!slots[j].isFilled){
                        //slots[i].position = slots[j].position
                            //slots[j].isFilled = true
                            //hasFoundSpot = true;
                            //break;
            //if(!hasFoundSpot)
                //slots[i].position = ogPosition
                //slots[i].isFilled = true

        }
    }
}
