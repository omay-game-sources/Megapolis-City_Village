using UnityEngine;

namespace MalbersAnimations
{
	public class RecoverBehavior : StateMachineBehaviour
	{
		public float smoothness;

		public float MaxDrag;

		public bool stillContraints;

		public bool Landing;

		private Animal animal;

		private Rigidbody rb;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
