using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadEvent : MonoBehaviour
	{
		public enum EventType
		{
			OnMouseEnter = 0,
			OnMouseExit = 1,
			OnMouseDown = 2,
			OnMouseUp = 3,
			OnTap = 4,
			OnFocusGain = 5,
			OnFocusLost = 6
		}

		public EventType eventType;

		public string message;

		public GameObject messageReceiver;

		private void Start()
		{
		}

		private void Invoke()
		{
		}
	}
}
