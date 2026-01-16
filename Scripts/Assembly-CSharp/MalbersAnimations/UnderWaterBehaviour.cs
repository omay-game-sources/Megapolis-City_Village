using UnityEngine;

namespace MalbersAnimations
{
	public class UnderWaterBehaviour : StateMachineBehaviour
	{
		public float Bank;

		public float upDownSmoothness;

		public float Ylimit;

		protected Rigidbody rb;

		protected Animal animal;

		protected Transform transform;

		protected Quaternion DeltaRotation;

		protected float UnderWaterShift;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
