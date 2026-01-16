using UnityEngine;

public class RootMotionBehaviour : StateMachineBehaviour
{
	public bool OnEnter;

	public bool RootMotionOnEnter;

	[Space]
	public bool OnExit;

	public bool RootMotionOnExit;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
