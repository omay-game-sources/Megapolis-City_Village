using UnityEngine;

namespace Cinemachine
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	public class CinemachineExternalCamera : CinemachineVirtualCameraBase
	{
		[NoSaveDuringPlay]
		public Transform m_LookAt;

		private Camera m_Camera;

		private CameraState m_State;

		public override CameraState State => default(CameraState);

		public override Transform LookAt
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override Transform Follow { get; set; }

		public override void UpdateCameraState(Vector3 worldUp, float deltaTime)
		{
		}
	}
}
