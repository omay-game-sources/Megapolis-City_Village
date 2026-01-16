using UnityEngine;

public class NoCollidersBehavior : StateMachineBehaviour
{
	public bool enter;

	public bool exit;

	private Collider[] cap;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
