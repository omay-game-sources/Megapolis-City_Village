using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class BlinkEyes : MonoBehaviour, IAnimatorListener
	{
		public Animator animator;

		public string parameter;

		public virtual void Eyes(int ID)
		{
		}

		public virtual void OnAnimatorBehaviourMessage(string message, object value)
		{
		}
	}
}
