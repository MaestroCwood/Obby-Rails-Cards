using UnityEngine;
using UnityEngine.EventSystems;

public class JetpackButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static bool Hold;

    public void OnPointerDown(PointerEventData eventData)
    {
        Hold = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Hold = false;
    }
}