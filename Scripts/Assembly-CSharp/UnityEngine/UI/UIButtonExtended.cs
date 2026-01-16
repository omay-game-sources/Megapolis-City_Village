using System;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UIButtonExtended : Button
	{
		public enum VisualState
		{
			Normal = 0,
			Highlighted = 1,
			Pressed = 2,
			Disabled = 3
		}

		[Serializable]
		public class StateChangeEvent : UnityEvent<VisualState, bool>
		{
		}

		public StateChangeEvent onStateChange;

		protected override void OnDisable()
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}
	}
}
