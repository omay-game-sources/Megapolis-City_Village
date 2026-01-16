using System;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UISelectField_Option : Toggle
	{
		[Serializable]
		public class SelectOptionEvent : UnityEvent<string>
		{
		}

		[Serializable]
		public class PointerUpEvent : UnityEvent<BaseEventData>
		{
		}

		public UISelectField selectField;

		public Text textComponent;

		private bool m_HasInitialized;

		public SelectOptionEvent onSelectOption;

		public PointerUpEvent onPointerUp;

		protected override void Start()
		{
		}

		public void Initialize(UISelectField select, Text text)
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public new bool IsPressed()
		{
			return false;
		}

		public bool IsHighlighted(BaseEventData eventData)
		{
			return false;
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
		}

		private void OnValueChanged(bool state)
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		private void DoTextStateTransition(SelectionState state, bool instant)
		{
		}

		private void StartColorTween(Color color, float duration)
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
