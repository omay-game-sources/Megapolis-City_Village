using UnityEngine.Events;

namespace UnityEngine.UI.Tweens
{
	public struct Vector3Tween : ITweenValue
	{
		public class Vector3TweenCallback : UnityEvent<Vector3>
		{
		}

		public class Vector3TweenFinishCallback : UnityEvent
		{
		}

		private Vector3 m_StartVector3;

		private Vector3 m_TargetVector3;

		private float m_Duration;

		private bool m_IgnoreTimeScale;

		private TweenEasing m_Easing;

		private Vector3TweenCallback m_Target;

		private Vector3TweenFinishCallback m_Finish;

		public Vector3 startVector3
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public Vector3 targetVector3
		{
			get
			{
				return default(Vector3);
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

		public void AddOnChangedCallback(UnityAction<Vector3> callback)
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
