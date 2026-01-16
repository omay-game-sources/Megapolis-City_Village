using System;
using UnityEngine;

namespace Cinemachine
{
	[Serializable]
	public struct CinemachineBlendDefinition
	{
		public enum Style
		{
			Cut = 0,
			EaseInOut = 1,
			EaseIn = 2,
			EaseOut = 3,
			HardIn = 4,
			HardOut = 5,
			Linear = 6
		}

		public Style m_Style;

		public float m_Time;

		public AnimationCurve BlendCurve => null;

		public CinemachineBlendDefinition(Style style, float time)
		{
			m_Style = default(Style);
			m_Time = 0f;
		}
	}
}
