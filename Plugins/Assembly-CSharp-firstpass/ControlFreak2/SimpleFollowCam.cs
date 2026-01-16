using UnityEngine;

namespace ControlFreak2
{
	public class SimpleFollowCam : MonoBehaviour
	{
		public Transform target;

		public bool followX;

		public bool followY;

		public bool followZ;

		public float smoothingTime;

		private Vector3 targetPos;

		private Vector3 followPosVel;

		private Vector3 offset;

		private void StoreOffset()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
