using UnityEngine;

namespace Cinemachine
{
	[SaveDuringPlay]
	public class CinemachineBasicMultiChannelPerlin : CinemachineComponentBase
	{
		[HideInInspector]
		public NoiseSettings m_NoiseProfile;

		public float m_AmplitudeGain;

		public float m_FrequencyGain;

		private bool mInitialized;

		private float mNoiseTime;

		private Vector3 mNoiseOffsets;

		public override bool IsValid => false;

		public override CinemachineCore.Stage Stage => default(CinemachineCore.Stage);

		public override void MutateCameraState(ref CameraState curState, float deltaTime)
		{
		}

		private void Initialize()
		{
		}

		private static Vector3 GetCombinedFilterResults(NoiseSettings.TransformNoiseParams[] noiseParams, float time, Vector3 noiseOffsets)
		{
			return default(Vector3);
		}
	}
}
