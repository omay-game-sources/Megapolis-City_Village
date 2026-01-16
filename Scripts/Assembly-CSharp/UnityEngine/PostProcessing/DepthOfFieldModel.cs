using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class DepthOfFieldModel : PostProcessingModel
	{
		public enum KernelSize
		{
			Small = 0,
			Medium = 1,
			Large = 2,
			VeryLarge = 3
		}

		[Serializable]
		public struct Settings
		{
			public float focusDistance;

			public float aperture;

			public float focalLength;

			public bool useCameraFov;

			public KernelSize kernelSize;

			public static Settings defaultSettings => default(Settings);
		}

		[SerializeField]
		private Settings m_Settings;

		public Settings settings
		{
			get
			{
				return default(Settings);
			}
			set
			{
			}
		}

		public override void Reset()
		{
		}
	}
}
