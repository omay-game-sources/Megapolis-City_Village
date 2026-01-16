using UnityEngine;
using UnityEngine.PostProcessing;

namespace Cinemachine.PostFX
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[SaveDuringPlay]
	public class CinemachinePostFX : MonoBehaviour
	{
		public PostProcessingProfile m_Profile;

		public bool m_FocusTracksTarget;

		public float m_FocusOffset;

		private CinemachineBrain mBrain;

		private PostProcessingBehaviour mPostProcessingBehaviour;

		private void Update()
		{
		}

		private void ConnectToBrain()
		{
		}

		private void OnDestroy()
		{
		}

		internal void PostFXHandler(CinemachineBrain brain)
		{
		}

		private CinemachinePostFX GetEffectivePostFX(ICinemachineCamera vcam)
		{
			return null;
		}

		private void OnCameraCut(CinemachineBrain brain)
		{
		}

		private static void StaticPostFXHandler(CinemachineBrain brain)
		{
		}

		[RuntimeInitializeOnLoadMethod]
		public static void InitializeModule()
		{
		}
	}
}
