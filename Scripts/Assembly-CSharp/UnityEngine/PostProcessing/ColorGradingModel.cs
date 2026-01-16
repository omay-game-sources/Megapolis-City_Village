using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class ColorGradingModel : PostProcessingModel
	{
		public enum Tonemapper
		{
			None = 0,
			ACES = 1,
			Neutral = 2
		}

		[Serializable]
		public struct TonemappingSettings
		{
			public Tonemapper tonemapper;

			public float neutralBlackIn;

			public float neutralWhiteIn;

			public float neutralBlackOut;

			public float neutralWhiteOut;

			public float neutralWhiteLevel;

			public float neutralWhiteClip;

			public static TonemappingSettings defaultSettings => default(TonemappingSettings);
		}

		[Serializable]
		public struct BasicSettings
		{
			public float postExposure;

			public float temperature;

			public float tint;

			public float hueShift;

			public float saturation;

			public float contrast;

			public static BasicSettings defaultSettings => default(BasicSettings);
		}

		[Serializable]
		public struct ChannelMixerSettings
		{
			public Vector3 red;

			public Vector3 green;

			public Vector3 blue;

			[HideInInspector]
			public int currentEditingChannel;

			public static ChannelMixerSettings defaultSettings => default(ChannelMixerSettings);
		}

		[Serializable]
		public struct LogWheelsSettings
		{
			public Color slope;

			public Color power;

			public Color offset;

			public static LogWheelsSettings defaultSettings => default(LogWheelsSettings);
		}

		[Serializable]
		public struct LinearWheelsSettings
		{
			public Color lift;

			public Color gamma;

			public Color gain;

			public static LinearWheelsSettings defaultSettings => default(LinearWheelsSettings);
		}

		public enum ColorWheelMode
		{
			Linear = 0,
			Log = 1
		}

		[Serializable]
		public struct ColorWheelsSettings
		{
			public ColorWheelMode mode;

			[TrackballGroup]
			public LogWheelsSettings log;

			[TrackballGroup]
			public LinearWheelsSettings linear;

			public static ColorWheelsSettings defaultSettings => default(ColorWheelsSettings);
		}

		[Serializable]
		public struct CurvesSettings
		{
			public ColorGradingCurve master;

			public ColorGradingCurve red;

			public ColorGradingCurve green;

			public ColorGradingCurve blue;

			public ColorGradingCurve hueVShue;

			public ColorGradingCurve hueVSsat;

			public ColorGradingCurve satVSsat;

			public ColorGradingCurve lumVSsat;

			[HideInInspector]
			public int e_CurrentEditingCurve;

			[HideInInspector]
			public bool e_CurveY;

			[HideInInspector]
			public bool e_CurveR;

			[HideInInspector]
			public bool e_CurveG;

			[HideInInspector]
			public bool e_CurveB;

			public static CurvesSettings defaultSettings => default(CurvesSettings);
		}

		[Serializable]
		public struct Settings
		{
			public TonemappingSettings tonemapping;

			public BasicSettings basic;

			public ChannelMixerSettings channelMixer;

			public ColorWheelsSettings colorWheels;

			public CurvesSettings curves;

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

		public bool isDirty { get; internal set; }

		public RenderTexture bakedLut { get; internal set; }

		public override void Reset()
		{
		}

		public override void OnValidate()
		{
		}
	}
}
