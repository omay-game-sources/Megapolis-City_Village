using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class AntialiasingModel : PostProcessingModel
	{
		public enum Method
		{
			Fxaa = 0,
			Taa = 1
		}

		public enum FxaaPreset
		{
			ExtremePerformance = 0,
			Performance = 1,
			Default = 2,
			Quality = 3,
			ExtremeQuality = 4
		}

		[Serializable]
		public struct FxaaQualitySettings
		{
			public float subpixelAliasingRemovalAmount;

			public float edgeDetectionThreshold;

			public float minimumRequiredLuminance;

			public static FxaaQualitySettings[] presets;
		}

		[Serializable]
		public struct FxaaConsoleSettings
		{
			public float subpixelSpreadAmount;

			public float edgeSharpnessAmount;

			public float edgeDetectionThreshold;

			public float minimumRequiredLuminance;

			public static FxaaConsoleSettings[] presets;
		}

		[Serializable]
		public struct FxaaSettings
		{
			public FxaaPreset preset;

			public static FxaaSettings defaultSettings => default(FxaaSettings);
		}

		[Serializable]
		public struct TaaSettings
		{
			public float jitterSpread;

			public float sharpen;

			public float stationaryBlending;

			public float motionBlending;

			public static TaaSettings defaultSettings => default(TaaSettings);
		}

		[Serializable]
		public struct Settings
		{
			public Method method;

			public FxaaSettings fxaaSettings;

			public TaaSettings taaSettings;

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
