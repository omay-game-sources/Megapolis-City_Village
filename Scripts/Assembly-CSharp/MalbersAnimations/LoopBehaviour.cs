using UnityEngine;

namespace MalbersAnimations
{
	public class LoopBehaviour : StateMachineBehaviour
	{
		public int IntIDExitValue;

		protected int CurrentLoop;

		protected int loop;

		private bool hasEntered;

		private Animal animal;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
