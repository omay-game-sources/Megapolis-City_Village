using UnityEngine;

namespace MalbersAnimations
{
	public class SleepBehavior : StateMachineBehaviour
	{
		public bool CyclesFromController;

		public int Cycles;

		public int transitionID;

		private int currentCycle;

		private Animal animal;

		private void CyclesToSleep(Animator animator, AnimatorStateInfo stateInfo)
		{
		}

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
