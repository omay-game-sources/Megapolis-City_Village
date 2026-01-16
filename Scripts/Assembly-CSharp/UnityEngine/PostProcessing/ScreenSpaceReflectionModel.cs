using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class ScreenSpaceReflectionModel : PostProcessingModel
	{
		public enum SSRResolution
		{
			High = 0,
			Low = 2
		}

		public enum SSRReflectionBlendType
		{
			PhysicallyBased = 0,
			Additive = 1
		}

		[Serializable]
		public struct IntensitySettings
		{
			public float reflectionMultiplier;

			public float fadeDistance;

			public float fresnelFade;

			public float fresnelFadePower;
		}

		[Serializable]
		public struct ReflectionSettings
		{
			public SSRReflectionBlendType blendType;

			public SSRResolution reflectionQuality;

			public float maxDistance;

			public int iterationCount;

			public int stepSize;

			public float widthModifier;

			public float reflectionBlur;

			public bool reflectBackfaces;
		}

		[Serializable]
		public struct ScreenEdgeMask
		{
			public float intensity;
		}

		[Serializable]
		public struct Settings
		{
			public ReflectionSettings reflection;

			public IntensitySettings intensity;

			public ScreenEdgeMask screenEdgeMask;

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
