using System;

namespace UnityEngine.PostProcessing
{
	[Serializable]
	public class VignetteModel : PostProcessingModel
	{
		public enum Mode
		{
			Classic = 0,
			Masked = 1
		}

		[Serializable]
		public struct Settings
		{
			public Mode mode;

			public Color color;

			public Vector2 center;

			public float intensity;

			public float smoothness;

			public float roundness;

			public Texture mask;

			public float opacity;

			public bool rounded;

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
