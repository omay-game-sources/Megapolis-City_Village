using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ricimi
{
	public class TintedButton : UIBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerUpHandler, IPointerDownHandler
	{
		[Serializable]
		public class ButtonClickedEvent : UnityEvent
		{
		}

		[SerializeField]
		private ButtonClickedEvent m_OnClick;

		private const float m_colorOffset = 0.2f;

		private bool m_pointerInside;

		private bool m_pointerPressed;

		public ButtonClickedEvent onClick
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual void OnPointerEnter(PointerEventData eventData)
		{
		}

		public virtual void OnPointerExit(PointerEventData eventData)
		{
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		private void Press()
		{
		}

		private void Unpress()
		{
		}

		private void Darken()
		{
		}

		private void Brighten()
		{
		}

		private IEnumerator DarkenColor(Image image)
		{
			return null;
		}

		private IEnumerator BrightenColor(Image image)
		{
			return null;
		}
	}
}
