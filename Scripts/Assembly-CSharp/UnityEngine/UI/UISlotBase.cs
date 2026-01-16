using System.Collections;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class UISlotBase : UIBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
	{
		public enum Transition
		{
			None = 0,
			ColorTint = 1,
			SpriteSwap = 2,
			Animation = 3
		}

		public enum DragKeyModifier
		{
			None = 0,
			Control = 1,
			Alt = 2,
			Shift = 3
		}

		protected GameObject m_CurrentDraggedObject;

		protected RectTransform m_CurrentDraggingPlane;

		public Graphic iconGraphic;

		[SerializeField]
		private bool m_DragAndDropEnabled;

		[SerializeField]
		private bool m_IsStatic;

		[SerializeField]
		private bool m_AllowThrowAway;

		[SerializeField]
		private DragKeyModifier m_DragKeyModifier;

		[SerializeField]
		private bool m_TooltipEnabled;

		[SerializeField]
		private float m_TooltipDelay;

		public Transition hoverTransition;

		public Graphic hoverTargetGraphic;

		public Color hoverNormalColor;

		public Color hoverHighlightColor;

		public float hoverTransitionDuration;

		public Sprite hoverOverrideSprite;

		public string hoverNormalTrigger;

		public string hoverHighlightTrigger;

		public Transition pressTransition;

		public Graphic pressTargetGraphic;

		public Color pressNormalColor;

		public Color pressPressColor;

		public float pressTransitionDuration;

		public Sprite pressOverrideSprite;

		public string pressNormalTrigger;

		public string pressPressTrigger;

		[SerializeField]
		private bool m_PressTransitionInstaOut;

		[SerializeField]
		private bool m_PressForceHoverNormal;

		private bool isPointerDown;

		private bool isPointerInside;

		private bool m_DragHasBegan;

		private bool m_DropPreformed;

		private bool m_IsTooltipShown;

		public bool dragAndDropEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool isStatic
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool allowThrowAway
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public DragKeyModifier dragKeyModifier
		{
			get
			{
				return default(DragKeyModifier);
			}
			set
			{
			}
		}

		public bool tooltipEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float tooltipDelay
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool pressTransitionInstaOut
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool pressForceHoverNormal
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool dropPreformed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public virtual void OnPointerEnter(PointerEventData eventData)
		{
		}

		public virtual void OnPointerExit(PointerEventData eventData)
		{
		}

		public virtual void OnTooltip(bool show)
		{
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		protected bool IsHighlighted(BaseEventData eventData)
		{
			return false;
		}

		protected bool IsPressed(BaseEventData eventData)
		{
			return false;
		}

		protected virtual void EvaluateAndTransitionHoveredState(bool instant)
		{
		}

		protected virtual void EvaluateAndTransitionPressedState(bool instant)
		{
		}

		protected virtual void StartColorTween(Graphic target, Color targetColor, float duration)
		{
		}

		protected virtual void DoSpriteSwap(Graphic target, Sprite newSprite)
		{
		}

		private void TriggerHoverStateAnimation(string triggername)
		{
		}

		private void TriggerPressStateAnimation(string triggername)
		{
		}

		public virtual bool IsAssigned()
		{
			return false;
		}

		public bool Assign(Sprite icon)
		{
			return false;
		}

		public bool Assign(Texture icon)
		{
			return false;
		}

		public virtual bool Assign(Object source)
		{
			return false;
		}

		public virtual void Unassign()
		{
		}

		public Sprite GetIconSprite()
		{
			return null;
		}

		public Texture GetIconTexture()
		{
			return null;
		}

		public Object GetIconAsObject()
		{
			return null;
		}

		public void SetIcon(Sprite iconSprite)
		{
		}

		public void SetIcon(Texture iconTex)
		{
		}

		public void ClearIcon()
		{
		}

		public virtual void OnBeginDrag(PointerEventData eventData)
		{
		}

		public virtual bool DragKeyModifierIsDown()
		{
			return false;
		}

		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		public virtual void OnDrop(PointerEventData eventData)
		{
		}

		public virtual void OnEndDrag(PointerEventData eventData)
		{
		}

		public virtual bool CanSwapWith(Object target)
		{
			return false;
		}

		public virtual bool PerformSlotSwap(Object targetObject)
		{
			return false;
		}

		protected virtual void OnAssignBySlotFailed(Object source)
		{
		}

		protected virtual void OnThrowAway()
		{
		}

		protected virtual void OnThrowAwayDenied()
		{
		}

		protected virtual void CreateTemporaryIcon(PointerEventData eventData)
		{
		}

		private void UpdateDraggedPosition(PointerEventData data)
		{
		}

		protected void InternalShowTooltip()
		{
		}

		protected void InternalHideTooltip()
		{
		}

		protected IEnumerator TooltipDelayedShow()
		{
			return null;
		}
	}
}
