using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class BloomModel : PostProcessingModel
	{
		[Serializable]
		public struct BloomSettings
		{
			public float intensity;

			public float threshold;

			public float softKnee;

			public float radius;

			public bool antiFlicker;

			public float thresholdLinear
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public static BloomSettings defaultSettings => default(BloomSettings);
		}

		[Serializable]
		public struct LensDirtSettings
		{
			public Texture texture;

			public float intensity;

			public static LensDirtSettings defaultSettings => default(LensDirtSettings);
		}

		[Serializable]
		public struct Settings
		{
			public BloomSettings bloom;

			public LensDirtSettings lensDirt;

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
