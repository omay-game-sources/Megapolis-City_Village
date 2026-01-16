using UnityEngine;

namespace MalbersAnimations
{
	public class MessagesBehavior : StateMachineBehaviour
	{
		public bool UseSendMessage;

		public MesssageItem[] onEnterMessage;

		public MesssageItem[] onExitMessage;

		public MesssageItem[] onTimeMessage;

		private IAnimatorListener[] listeners;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void DeliverMessage(MesssageItem m, Animator anim)
		{
		}

		private void DeliverListener(MesssageItem m, IAnimatorListener listener)
		{
		}
	}
}
