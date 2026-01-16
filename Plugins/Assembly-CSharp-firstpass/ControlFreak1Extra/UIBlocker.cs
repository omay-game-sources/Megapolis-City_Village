using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ControlFreak1Extra
{
	public class UIBlocker : Graphic, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
	{
		void IPointerUpHandler.OnPointerUp(PointerEventData data)
		{
		}

		void IPointerDownHandler.OnPointerDown(PointerEventData data)
		{
		}

		void IDragHandler.OnDrag(PointerEventData data)
		{
		}

		public override bool Raycast(Vector2 sp, Camera cam)
		{
			return false;
		}

		protected override void OnEnable()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
