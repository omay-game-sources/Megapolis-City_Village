namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UISelectField_Label : MonoBehaviour
	{
		public enum TransitionType
		{
			None = 0,
			CrossFade = 1
		}

		public Text textComponent;

		public TransitionType transitionType;

		public ColorBlockExtended colors;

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

		private void TriggerAnimation(string trigger)
		{
		}
	}
}
