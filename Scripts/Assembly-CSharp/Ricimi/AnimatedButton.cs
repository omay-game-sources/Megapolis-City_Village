using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Ricimi
{
	public class AnimatedButton : UIBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		[Serializable]
		public class ButtonClickedEvent : UnityEvent
		{
		}

		public bool interactable;

		public bool enter;

		[SerializeField]
		private ButtonClickedEvent m_OnClick;

		private Animator m_animator;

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

		protected override void Start()
		{
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		private void Press()
		{
		}

		private new void OnEnable()
		{
		}

		private void InvokeOnClickAction()
		{
		}
	}
}
