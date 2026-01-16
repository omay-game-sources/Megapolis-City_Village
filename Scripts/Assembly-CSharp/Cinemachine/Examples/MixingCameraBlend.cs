using UnityEngine;

namespace Cinemachine.Examples
{
	public class MixingCameraBlend : MonoBehaviour
	{
		public enum AxisEnum
		{
			X = 0,
			Z = 1,
			XZ = 2
		}

		public Transform followTarget;

		public float initialBottomWeight;

		public AxisEnum axisToTrack;

		private CinemachineMixingCamera vcam;

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
