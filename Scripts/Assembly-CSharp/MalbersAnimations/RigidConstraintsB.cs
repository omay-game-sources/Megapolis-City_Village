using UnityEngine;

namespace MalbersAnimations
{
	public class RigidConstraintsB : StateMachineBehaviour
	{
		public bool PosX;

		public bool PosY;

		public bool PosZ;

		public bool RotX;

		public bool RotY;

		public bool RotZ;

		public bool OnEnter;

		public bool OnExit;

		protected int Amount;

		private Rigidbody rb;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
