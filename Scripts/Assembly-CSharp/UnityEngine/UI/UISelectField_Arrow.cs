namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UISelectField_Arrow : MonoBehaviour
	{
		public Graphic targetGraphic;

		public Selectable.Transition transitionType;

		public ColorBlockExtended colors;

		public SpriteStateExtended spriteState;

		public AnimationTriggersExtended animationTriggers;

		protected void Awake()
		{
		}

		public void UpdateState(UISelectField.VisualState state)
		{
		}

		public void UpdateState(UISelectField.VisualState state, bool instant)
		{
		}

		private void StartColorTween(Color color, bool instant)
		{
		}

		private void DoSpriteSwap(Sprite newSprite)
		{
		}

		private void TriggerAnimation(string trigger)
		{
		}
	}
}
