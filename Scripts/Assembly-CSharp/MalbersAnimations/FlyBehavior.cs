using UnityEngine;

namespace MalbersAnimations
{
	public class FlyBehavior : StateMachineBehaviour
	{
		public float DownAcceleration;

		public float FallRecovery;

		private float acceleration;

		private Rigidbody rb;

		private Animal animal;

		private float time;

		private Vector3 v;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
