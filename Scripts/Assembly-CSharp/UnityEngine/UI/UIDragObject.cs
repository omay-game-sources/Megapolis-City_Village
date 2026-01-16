using System;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UIDragObject : UIBehaviour, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		[Serializable]
		public class BeginDragEvent : UnityEvent<BaseEventData>
		{
		}

		[Serializable]
		public class EndDragEvent : UnityEvent<BaseEventData>
		{
		}

		[Serializable]
		public class DragEvent : UnityEvent<BaseEventData>
		{
		}

		[SerializeField]
		private RectTransform m_Target;

		[SerializeField]
		private bool m_Horizontal;

		[SerializeField]
		private bool m_Vertical;

		[SerializeField]
		private bool m_Inertia;

		[SerializeField]
		private float m_DampeningRate;

		[SerializeField]
		private bool m_ConstrainWithinCanvas;

		[SerializeField]
		private bool m_ConstrainDrag;

		[SerializeField]
		private bool m_ConstrainInertia;

		private Canvas m_Canvas;

		private RectTransform m_CanvasRectTransform;

		private Vector2 m_PointerStartPosition;

		private Vector2 m_TargetStartPosition;

		private Vector2 m_Velocity;

		private bool m_Dragging;

		private Vector2 m_LastPosition;

		public BeginDragEvent onBeginDrag;

		public EndDragEvent onEndDrag;

		public DragEvent onDrag;

		public RectTransform target
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool horizontal
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool vertical
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool inertia
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float dampeningRate
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool constrainWithinCanvas
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override void Awake()
		{
		}

		protected override void OnTransformParentChanged()
		{
		}

		public override bool IsActive()
		{
			return false;
		}

		public void StopMovement()
		{
		}

		public void OnBeginDrag(PointerEventData data)
		{
		}

		public void OnEndDrag(PointerEventData data)
		{
		}

		public void OnDrag(PointerEventData data)
		{
		}

		protected virtual void LateUpdate()
		{
		}

		protected Vector3 Dampen(ref Vector2 velocity, float strength, float delta)
		{
			return default(Vector3);
		}

		protected Vector2 ClampToScreen(Vector2 position)
		{
			return default(Vector2);
		}

		protected Vector2 ClampToCanvas(Vector2 position)
		{
			return default(Vector2);
		}
	}
}
