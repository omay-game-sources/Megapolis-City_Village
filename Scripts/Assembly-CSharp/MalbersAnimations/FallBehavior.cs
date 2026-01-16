using UnityEngine;

namespace MalbersAnimations
{
	public class FallBehavior : StateMachineBehaviour
	{
		private RaycastHit FallRay;

		public float LowerDistance;

		private float animalFloat;

		private Animal animal;

		private Rigidbody rb;

		private float MaxHeight;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
