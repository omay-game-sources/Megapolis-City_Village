namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	public class UITab : Toggle
	{
		public enum TextTransition
		{
			None = 0,
			ColorTint = 1
		}

		[SerializeField]
		private GameObject m_TargetContent;

		[SerializeField]
		private Image m_ImageTarget;

		[SerializeField]
		private Transition m_ImageTransition;

		[SerializeField]
		private ColorBlockExtended m_ImageColors;

		[SerializeField]
		private SpriteStateExtended m_ImageSpriteState;

		[SerializeField]
		private AnimationTriggersExtended m_ImageAnimationTriggers;

		[SerializeField]
		private Text m_TextTarget;

		[SerializeField]
		private TextTransition m_TextTransition;

		[SerializeField]
		private ColorBlockExtended m_TextColors;

		private SelectionState m_CurrentState;

		protected override void OnEnable()
		{
		}

		protected void OnToggleStateChanged(bool state)
		{
		}

		private void EvaluateAndToggleContent()
		{
		}

		private void InternalEvaluateAndTransitionState(bool instant)
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		private void StartColorTween(Graphic target, Color targetColor, float duration)
		{
		}

		private void DoSpriteSwap(Image target, Sprite newSprite)
		{
		}

		private void TriggerAnimation(GameObject target, string triggername)
		{
		}

		public void Activate()
		{
		}
	}
}
