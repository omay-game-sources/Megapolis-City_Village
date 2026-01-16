using System.Collections;
using UnityEngine;

namespace MalbersAnimations
{
	public class ScaleBonesFix : MonoBehaviour, IAnimatorListener
	{
		public Transform fixGameObject;

		public Vector3 Offset;

		public float duration;

		public void FixHeight(bool active)
		{
		}

		public virtual void OnAnimatorBehaviourMessage(string message, object value)
		{
		}

		public IEnumerator SmoothFix(bool active)
		{
			return null;
		}
	}
}
