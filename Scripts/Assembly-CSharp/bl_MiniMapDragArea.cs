using UnityEngine;
using UnityEngine.EventSystems;

public class bl_MiniMapDragArea : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private bl_MiniMap MiniMap;

	private Vector2 origin;

	private Vector2 direction;

	private Vector2 smoothDirection;

	private bool touched;

	private int pointerID;

	private Texture2D cursorIcon;

	private void Awake()
	{
	}

	public void OnPointerDown(PointerEventData data)
	{
	}

	public void OnDrag(PointerEventData data)
	{
	}

	public void OnPointerUp(PointerEventData data)
	{
	}
}
