using System.Collections;
using UnityEngine;

namespace MalbersAnimations
{
	public class Tweener : MonoBehaviour
	{
		public Transform target;

		public float time;

		public AnimationCurve curve;

		private void Update()
		{
		}

		private IEnumerator MoveToPosition(Vector3 newPosition, float time)
		{
			return null;
		}

		private IEnumerator MoveToPositionEaseIn(Vector3 endPos, float time)
		{
			return null;
		}

		private IEnumerator MoveToPositionCurve(Vector3 endPos, float time)
		{
			return null;
		}
	}
}
