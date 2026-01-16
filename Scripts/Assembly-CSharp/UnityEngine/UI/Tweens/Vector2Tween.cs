using UnityEngine.Events;

namespace UnityEngine.UI.Tweens
{
	public struct Vector2Tween : ITweenValue
	{
		public class Vector2TweenCallback : UnityEvent<Vector2>
		{
		}

		public class Vector2TweenFinishCallback : UnityEvent
		{
		}

		private Vector2 m_StartVector2;

		private Vector2 m_TargetVector2;

		private float m_Duration;

		private bool m_IgnoreTimeScale;

		private TweenEasing m_Easing;

		private Vector2TweenCallback m_Target;

		private Vector2TweenFinishCallback m_Finish;

		public Vector2 startVector2
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 targetVector2
		{
			get
			{
				return default(Vector2);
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

		public void TweenValue(float floatPercentage)
		{
		}

		public void AddOnChangedCallback(UnityAction<Vector2> callback)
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
