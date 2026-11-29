using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Cursor Settings")]
    [SerializeField] private Texture2D _handCursor;
    [SerializeField] private Vector2 _hotspot = Vector2.zero;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_handCursor != null)
        {
            Cursor.SetCursor(_handCursor, _hotspot, CursorMode.Auto);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void OnDisable()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}