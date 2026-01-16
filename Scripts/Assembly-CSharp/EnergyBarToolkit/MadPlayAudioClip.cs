using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadPlayAudioClip : MonoBehaviour
	{
		public enum EventType
		{
			OnMouseEnter = 0,
			OnMouseExit = 1,
			OnMouseDown = 2,
			OnMouseUp = 3,
			OnTouchEnter = 4,
			OnTouchExit = 5,
			OnFocus = 6,
			OnFocusLost = 7
		}

		public EventType eventType;

		public AudioClip audioClip;

		public float volume;

		private void OnEnable()
		{
		}

		private void Invoke(MadSprite sprite)
		{
		}
	}
}
