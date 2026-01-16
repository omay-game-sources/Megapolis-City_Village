using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class EyeAdaptationModel : PostProcessingModel
	{
		public enum EyeAdaptationType
		{
			Progressive = 0,
			Fixed = 1
		}

		[Serializable]
		public struct Settings
		{
			public float lowPercent;

			public float highPercent;

			public float minLuminance;

			public float maxLuminance;

			public float keyValue;

			public bool dynamicKeyValue;

			public EyeAdaptationType adaptationType;

			public float speedUp;

			public float speedDown;

			public int logMin;

			public int logMax;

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
