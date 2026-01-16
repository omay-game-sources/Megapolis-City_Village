using System;
using UnityEngine;

public sealed class SpaceshipController : MonoBehaviour
{
	[Serializable]
	private struct CameraLookAtPointOffsetSettings
	{
		public Vector2 OnIdle;

		public Vector2 OnMaxSpeed;

		public Vector2 OnTurn;

		public Vector2 Smooth;
	}

	[Serializable]
	private struct CameraSettings
	{
		public float Angle;

		public CameraLookAtPointOffsetSettings LookAtPointOffset;

		public float Offset;

		public float OnRollCompensationFactor;

		public float PositionSmooth;

		public float RotationSmooth;

		public Camera TargetCamera;
	}

	private enum InputMode
	{
		Keyboard = 0,
		KeyboardAndMouse = 1
	}

	[Serializable]
	private struct InputSettings
	{
		public KeyboardSettings Keyboard;

		public InputMode Mode;

		public MouseSettings Mouse;

		public Vector4 Response;
	}

	[Serializable]
	private struct KeyboardInputNames
	{
		public string AxisX;

		public string AxisY;

		public string AxisZ;

		public string Throttle;
	}

	[Serializable]
	private struct KeyboardSettings
	{
		public KeyboardInputNames InputNames;

		public float Sensitivity;

		public float SensitivityOnMaxSpeed;
	}

	[Serializable]
	private struct MouseSettings
	{
		public Vector2 ActiveArea;

		public float MovementThreshold;

		public float Sensitivity;

		public float SensitivityOnMaxSpeed;
	}

	[Serializable]
	private struct SpaceshipSettings
	{
		public AnimationCurve AccelerationCurve;

		public Transform Avatar;

		public float BankAngleSmooth;

		public Vector3 Maneuverability;

		public float MaxBankAngleOnTurn;

		public Vector2 SpeedRange;
	}

	private const float IdleCameraDistanceSmooth = 0.85f;

	private static readonly Vector3[] RotationDirections;

	private Transform m_cachedCameraTransform;

	[SerializeField]
	private CameraSettings m_camera;

	private float m_idleCameraDistance;

	private Quaternion m_initialAvatarRotation;

	private float m_initialCameraFOV;

	[SerializeField]
	private InputSettings m_input;

	private Vector2 m_lookAtPointOffset;

	[SerializeField]
	private SpaceshipSettings m_spaceship;

	public Transform CachedTransform { get; private set; }

	public Vector3 CameraOffsetVector => default(Vector3);

	public float CurrentSpeed => 0f;

	public Vector4 RawInput { get; private set; }

	public Vector4 SmoothedInput { get; private set; }

	public float SpeedFactor => 0f;

	private void Awake()
	{
	}

	private void LateUpdate()
	{
	}

	private void Update()
	{
	}

	private void UpdateCamera()
	{
	}

	private void UpdateInput()
	{
	}

	private void UpdateOrientationAndPosition()
	{
	}
}
