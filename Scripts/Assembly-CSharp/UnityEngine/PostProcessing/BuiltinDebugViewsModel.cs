using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class BuiltinDebugViewsModel : PostProcessingModel
	{
		[Serializable]
		public struct DepthSettings
		{
			public float scale;

			public static DepthSettings defaultSettings => default(DepthSettings);
		}

		[Serializable]
		public struct MotionVectorsSettings
		{
			public float sourceOpacity;

			public float motionImageOpacity;

			public float motionImageAmplitude;

			public float motionVectorsOpacity;

			public int motionVectorsResolution;

			public float motionVectorsAmplitude;

			public static MotionVectorsSettings defaultSettings => default(MotionVectorsSettings);
		}

		public enum Mode
		{
			None = 0,
			Depth = 1,
			Normals = 2,
			MotionVectors = 3,
			AmbientOcclusion = 4,
			EyeAdaptation = 5,
			FocusPlane = 6,
			PreGradingLog = 7,
			LogLut = 8,
			UserLut = 9
		}

		[Serializable]
		public struct Settings
		{
			public Mode mode;

			public DepthSettings depth;

			public MotionVectorsSettings motionVectors;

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

		public bool willInterrupt => false;

		public override void Reset()
		{
		}

		public bool IsModeActive(Mode mode)
		{
			return false;
		}
	}
}
