using UnityEngine;
using UnityEngine.Events;

public class DragDropObj : Interactable
{
    public UnityEvent onClick;
    bool isFilled; // is this drag and drop spot filled
    Vector3 size; //size of slot
    Vector3 position; //position of slot
    Vector3 snapArea; //when it is in this area and you let go it snaps to position

    void Start()
    {
        
    }


    void Update()
    {
        
    }
}
