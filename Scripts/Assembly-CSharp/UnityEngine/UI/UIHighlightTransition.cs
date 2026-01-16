using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIHighlightTransition : MonoBehaviour, IEventSystemHandler, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
	{
		public enum VisualState
		{
			Normal = 0,
			Highlighted = 1,
			Selected = 2
		}

		public enum Transition
		{
			None = 0,
			ColorTint = 1,
			SpriteSwap = 2,
			Animation = 3
		}

		[SerializeField]
		private Transition m_Transition;

		[SerializeField]
		private Color m_NormalColor;

		[SerializeField]
		private Color m_HighlightedColor;

		[SerializeField]
		private Color m_SelectedColor;

		[SerializeField]
		private float m_Duration;

		[SerializeField]
		private float m_ColorMultiplier;

		[SerializeField]
		private Sprite m_HighlightedSprite;

		[SerializeField]
		private Sprite m_SelectedSprite;

		[SerializeField]
		private string m_NormalTrigger;

		[SerializeField]
		private string m_HighlightedTrigger;

		[SerializeField]
		private string m_SelectedTrigger;

		[SerializeField]
		private Graphic m_TargetGraphic;

		[SerializeField]
		private GameObject m_TargetGameObject;

		private bool m_Highlighted;

		private bool m_Selected;

		public Transition transition
		{
			get
			{
				return default(Transition);
			}
			set
			{
			}
		}

		public Graphic targetGraphic
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject targetGameObject
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Animator animator => null;

		protected void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		protected void InstantClearState()
		{
		}

		private void InternalEvaluateAndTransitionToNormalState(bool instant)
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		public void OnDeselect(BaseEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		protected virtual void DoStateTransition(VisualState state, bool instant)
		{
		}

		private void StartColorTween(Color targetColor, bool instant)
		{
		}

		private void DoSpriteSwap(Sprite newSprite)
		{
		}

		private void TriggerAnimation(string triggername)
		{
		}
	}
}
