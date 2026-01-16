using UnityEngine;

namespace MalbersAnimations
{
	public class MFreeLookCamera : MonoBehaviour
	{
		public enum UpdateType
		{
			FixedUpdate = 0,
			LateUpdate = 1,
			Update = 2
		}

		public Transform m_Target;

		public UpdateType updateType;

		private Transform cam;

		private Transform pivot;

		public float m_MoveSpeed;

		public float m_TurnSpeed;

		public float m_TurnSmoothing;

		public float m_TiltMax;

		public float m_TiltMin;

		public bool m_LockCursor;

		[Space]
		public FreeLookCameraState startState;

		private float m_LookAngle;

		private float m_TiltAngle;

		private const float k_LookDistance = 100f;

		private Vector3 m_PivotEulers;

		private Quaternion m_PivotTargetRot;

		private Quaternion m_TransformTargetRot;

		private float x;

		private float y;

		public Transform Target => null;

		public Transform Cam
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Transform Pivot
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected void Awake()
		{
		}

		public virtual void SetState(FreeLookCameraState profile)
		{
		}

		protected void FollowTarget(float deltaTime)
		{
		}

		private void HandleRotationMovement()
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		private void LateUpdate()
		{
		}

		public virtual void SetTarget(Transform newTransform)
		{
		}

		public virtual void SetTarget(GameObject newGO)
		{
		}
	}
}
