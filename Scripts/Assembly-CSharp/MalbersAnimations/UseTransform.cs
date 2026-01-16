using UnityEngine;

namespace MalbersAnimations
{
	public class UseTransform : MonoBehaviour
	{
		public enum UpdateMode
		{
			Update = 0,
			LateUpdate = 1,
			FixedUpdate = 2
		}

		public Transform Reference;

		public UpdateMode updateMode;

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void FixedUpdate()
		{
		}

		private void SetTransformReference()
		{
		}
	}
}
