using System;

namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIButtonExtended_Target : MonoBehaviour
	{
		[Serializable]
		public struct SpriteState
		{
			[SerializeField]
			private Sprite m_HighlightedSprite;

			[SerializeField]
			private Sprite m_PressedSprite;

			[SerializeField]
			private Sprite m_DisabledSprite;

			public Sprite highlightedSprite
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public Sprite pressedSprite
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public Sprite disabledSprite
			{
				get
				{
					return null;
				}
				set
				{
				}
			}
		}

		[SerializeField]
		private Selectable.Transition m_Transition;

		[SerializeField]
		private ColorBlock m_Colors;

		[SerializeField]
		private SpriteState m_SpriteState;

		[SerializeField]
		private AnimationTriggers m_AnimationTriggers;

		[SerializeField]
		private Graphic m_TargetGraphic;

		[SerializeField]
		private GameObject m_TargetGameObject;

		public Selectable.Transition transition
		{
			get
			{
				return default(Selectable.Transition);
			}
			set
			{
			}
		}

		public ColorBlock colors
		{
			get
			{
				return default(ColorBlock);
			}
			set
			{
			}
		}

		public SpriteState spriteState
		{
			get
			{
				return default(SpriteState);
			}
			set
			{
			}
		}

		public AnimationTriggers animationTriggers
		{
			get
			{
				return null;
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

		public UIButtonExtended button => null;

		protected void Awake()
		{
		}

		protected void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		protected void OnDestroy()
		{
		}

		protected void InstantClearState()
		{
		}

		private void InternalEvaluateAndTransitionToNormalState(bool instant)
		{
		}

		protected virtual void OnStateChange(UIButtonExtended.VisualState state, bool instant)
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
