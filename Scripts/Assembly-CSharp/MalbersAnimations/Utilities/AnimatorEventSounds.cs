using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class AnimatorEventSounds : MonoBehaviour
	{
		public List<EventSound> m_EventSound;

		public AudioSource _audioSource;

		protected Animator anim;

		private void Start()
		{
		}

		public virtual void PlaySound(AnimationEvent e)
		{
		}
	}
}
