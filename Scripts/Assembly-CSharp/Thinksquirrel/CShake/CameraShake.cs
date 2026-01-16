using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Thinksquirrel.CShake
{
	public class CameraShake : CameraShakeBase
	{
		public enum ShakeType
		{
			CameraMatrix = 0,
			LocalPosition = 1
		}

		internal class ShakeState
		{
			internal readonly ShakeType _shakeType;

			internal readonly Vector3 _startPosition;

			internal readonly Quaternion _startRotation;

			internal readonly Vector2 _uiStartPosition;

			internal Vector3 _shakePosition;

			internal Quaternion _shakeRotation;

			internal Vector2 _uiShakePosition;

			internal ShakeState(ShakeType shakeType, Vector3 position, Quaternion rotation, Vector2 uiPosition)
			{
			}
		}

		[SerializeField]
		private List<Camera> m_Cameras;

		[SerializeField]
		private ShakeType m_ShakeType;

		[SerializeField]
		private int m_NumberOfShakes;

		[SerializeField]
		private Vector3 m_ShakeAmount;

		[SerializeField]
		private Vector3 m_RotationAmount;

		[SerializeField]
		private float m_Distance;

		[SerializeField]
		private float m_Speed;

		[SerializeField]
		private float m_Decay;

		[SerializeField]
		private float m_UiShakeModifier;

		[SerializeField]
		private bool m_MultiplyByTimeScale;

		private Rect m_ShakeRect;

		private bool m_Shaking;

		private bool m_Cancelling;

		private readonly List<Vector3> m_MatrixOffsetCache;

		private readonly List<Quaternion> m_MatrixRotationCache;

		private readonly List<Vector3> m_OffsetCache;

		private readonly List<Quaternion> m_RotationCache;

		private readonly List<bool> m_IgnoreMatrixCache;

		private readonly List<bool> m_IgnorePositionCache;

		private readonly Dictionary<Camera, List<ShakeState>> m_States;

		private readonly Dictionary<Camera, int> m_ShakeCount;

		private const float minShakeValue = 0.001f;

		private const float minRotationValue = 0.001f;

		private static readonly List<CameraShake> m_Components;

		public List<Camera> cameras
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ShakeType shakeType
		{
			get
			{
				return default(ShakeType);
			}
			set
			{
			}
		}

		public int numberOfShakes
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Vector3 shakeAmount
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public Vector3 rotationAmount
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public float distance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float speed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float decay
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[Obsolete]
		public float guiShakeModifier
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float uiShakeModifier
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool multiplyByTimeScale
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Rect uiShakeRect
		{
			get
			{
				return default(Rect);
			}
			set
			{
			}
		}

		[Obsolete]
		public static CameraShake instance => null;

		[Obsolete]
		public static bool isShaking => false;

		[Obsolete]
		public static bool isCancelling => false;

		[Obsolete]
		public event Action cameraShakeStarted
		{
			add
			{
			}
			remove
			{
			}
		}

		[Obsolete]
		public event Action allCameraShakesCompleted
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action onStartShaking
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action onEndShaking
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action onPreShake
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action onPostShake
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public static CameraShake[] GetComponents()
		{
			return null;
		}

		public static void ShakeAll()
		{
		}

		public static void ShakeAll(ShakeType shakeType, int numberOfShakes, Vector3 shakeAmount, Vector3 rotationAmount, float distance, float speed, float decay, float uiShakeModifier, bool multiplyByTimeScale)
		{
		}

		public static void ShakeAll(Action callback)
		{
		}

		public static void ShakeAll(ShakeType shakeType, int numberOfShakes, Vector3 shakeAmount, Vector3 rotationAmount, float distance, float speed, float decay, float uiShakeModifier, bool multiplyByTimeScale, Action callback)
		{
		}

		public static void CancelAllShakes()
		{
		}

		public static void CancelAllShakes(float time)
		{
		}

		public bool IsShaking()
		{
			return false;
		}

		public bool IsCancelling()
		{
			return false;
		}

		public void Shake()
		{
		}

		public void Shake(ShakeType shakeType, int numberOfShakes, Vector3 shakeAmount, Vector3 rotationAmount, float distance, float speed, float decay, float uiShakeModifier, bool multiplyByTimeScale)
		{
		}

		public void Shake(Action callback)
		{
		}

		public void Shake(ShakeType shakeType, int numberOfShakes, Vector3 shakeAmount, Vector3 rotationAmount, float distance, float speed, float decay, float uiShakeModifier, bool multiplyByTimeScale, Action callback)
		{
		}

		public void CancelShake()
		{
		}

		public void CancelShake(float time)
		{
		}

		public void BeginShakeGUI()
		{
		}

		public void EndShakeGUI()
		{
		}

		public void BeginShakeGUILayout()
		{
		}

		public void EndShakeGUILayout()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		private IEnumerator DoShake_Internal(Camera cam, Vector3 seed, ShakeType shakeType, int numberOfShakes, Vector3 shakeAmount, Vector3 rotationAmount, float distance, float speed, float decay, float uiShakeModifier, bool multiplyByTimeScale, Action callback)
		{
			return null;
		}

		private void CheckShakeRect()
		{
		}

		private void ResetState(Camera cam)
		{
		}

		private IEnumerator DoResetState(IList<Camera> cameras, IDictionary<Camera, int> shakeCount, float time)
		{
			return null;
		}

		private static Vector3 GetGeometricAvg(IList<ShakeState> states, bool position)
		{
			return default(Vector3);
		}

		private static Quaternion GetAvgRotation(IList<ShakeState> states)
		{
			return default(Quaternion);
		}

		private static float GetPixelWidth(Transform cachedTransform, Camera cachedCamera)
		{
			return 0f;
		}

		private static Quaternion QuaternionFromMatrix(Matrix4x4 m)
		{
			return default(Quaternion);
		}

		private static void NormalizeQuaternion(ref Quaternion q)
		{
		}
	}
}
