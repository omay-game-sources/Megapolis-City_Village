using System;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UISelectField_List : Selectable
	{
		public enum State
		{
			Opened = 0,
			Closed = 1
		}

		[Serializable]
		public class AnimationFinishEvent : UnityEvent<State>
		{
		}

		public AnimationFinishEvent onAnimationFinish;

		public UnityEvent onDimensionsChange;

		private string m_AnimationOpenTrigger;

		private string m_AnimationCloseTrigger;

		private State m_State;

		protected override void Start()
		{
		}

		protected override void OnRectTransformDimensionsChange()
		{
		}

		public void SetTriggers(string openTrigger, string closeTrigger)
		{
		}

		protected void Update()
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
	}
}
