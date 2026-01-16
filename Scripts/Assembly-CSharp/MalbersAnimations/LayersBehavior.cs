using UnityEngine;

namespace MalbersAnimations
{
	public class LayersBehavior : StateMachineBehaviour
	{
		public LayersActivation[] layers;

		private AnimatorTransitionInfo transition;

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
