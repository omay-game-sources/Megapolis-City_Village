using System;
using UnityEngine;

namespace Cinemachine
{
	public sealed class NoiseSettings : ScriptableObject
	{
		[Serializable]
		public struct NoiseParams
		{
			public float Amplitude;

			public float Frequency;
		}

		[Serializable]
		public struct TransformNoiseParams
		{
			public NoiseParams X;

			public NoiseParams Y;

			public NoiseParams Z;
		}

		[SerializeField]
		private TransformNoiseParams[] m_Position;

		[SerializeField]
		private TransformNoiseParams[] m_Orientation;

		public TransformNoiseParams[] PositionNoise => null;

		public TransformNoiseParams[] OrientationNoise => null;
	}
}
