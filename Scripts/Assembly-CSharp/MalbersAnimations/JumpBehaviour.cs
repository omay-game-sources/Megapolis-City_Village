using UnityEngine;

namespace MalbersAnimations
{
	public class JumpBehaviour : StateMachineBehaviour
	{
		public float fallRay;

		public float treshold;

		public float willFall;

		public float startEdge;

		public float finishEdge;

		public float CliffRay;

		[Space]
		public float JumpMultiplier;

		private float jumpPoint;

		private float Rb_Y_Speed;

		private RaycastHit JumpRay;

		private Animal animal;

		private Rigidbody rb;

		private Vector3 JumpControl;

		private float smooth;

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
