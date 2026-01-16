using UnityEngine;

namespace MalbersAnimations
{
	public class SoundBehavior : StateMachineBehaviour
	{
		public AudioClip[] sounds;

		public bool playOnEnter;

		public bool playOnTime;

		public float NormalizedTime;

		[Space]
		public float pitch;

		public float volume;

		private AudioSource _audio;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void PlaySound()
		{
		}
	}
}
