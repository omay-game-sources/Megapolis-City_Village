namespace Cinemachine
{
	[SaveDuringPlay]
	public class CinemachinePOV : CinemachineComponentBase
	{
		public AxisState m_VerticalAxis;

		public AxisState m_HorizontalAxis;

		public override bool IsValid => false;

		public override CinemachineCore.Stage Stage => default(CinemachineCore.Stage);

		private void OnValidate()
		{
		}

		private void OnEnable()
		{
		}

		public override void MutateCameraState(ref CameraState curState, float deltaTime)
		{
		}
	}
}
