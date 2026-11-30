using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class OnHoverAndExit : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Interactable.cs handles objects in physical space this is for UI stuff

    public UnityEvent onEnter;
    public UnityEvent onExit;
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        onEnter.Invoke();
    }

    public void OnPointerExit(PointerEventData pointerEventData)
    {
        onExit.Invoke();
    }
}
