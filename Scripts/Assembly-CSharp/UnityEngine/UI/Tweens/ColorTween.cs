using UnityEngine.Events;

namespace UnityEngine.UI.Tweens
{
	public struct ColorTween : ITweenValue
	{
		public enum ColorTweenMode
		{
			All = 0,
			RGB = 1,
			Alpha = 2
		}

		public class ColorTweenCallback : UnityEvent<Color>
		{
		}

		public class ColorTweenFinishCallback : UnityEvent
		{
		}

		private Color m_StartColor;

		private Color m_TargetColor;

		private float m_Duration;

		private bool m_IgnoreTimeScale;

		private TweenEasing m_Easing;

		private ColorTweenMode m_TweenMode;

		private ColorTweenCallback m_Target;

		private ColorTweenFinishCallback m_Finish;

		public Color startColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color targetColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public float duration
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool ignoreTimeScale
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public TweenEasing easing
		{
			get
			{
				return default(TweenEasing);
			}
			set
			{
			}
		}

		public ColorTweenMode tweenMode
		{
			get
			{
				return default(ColorTweenMode);
			}
			set
			{
			}
		}

		public void TweenValue(float floatPercentage)
		{
		}

		public void AddOnChangedCallback(UnityAction<Color> callback)
		{
		}

		public void AddOnFinishCallback(UnityAction callback)
		{
		}

		public bool GetIgnoreTimescale()
		{
			return false;
		}

		public float GetDuration()
		{
			return 0f;
		}

		public bool ValidTarget()
		{
			return false;
		}

		public void Finished()
		{
		}
	}
}
