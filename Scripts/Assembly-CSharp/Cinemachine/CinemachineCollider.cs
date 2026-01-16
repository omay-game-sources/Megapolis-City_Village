using System.Collections.Generic;
using UnityEngine;

namespace Cinemachine
{
	[ExecuteInEditMode]
	[SaveDuringPlay]
	public class CinemachineCollider : CinemachineExtension
	{
		public enum ResolutionStrategy
		{
			PullCameraForward = 0,
			PreserveCameraHeight = 1,
			PreserveCameraDistance = 2
		}

		private class VcamExtraState
		{
			public Vector3 m_previousDisplacement;

			public float colliderDisplacement;

			public bool targetObscured;

			public List<Vector3> debugResolutionPath;

			public void AddPointToDebugPath(Vector3 p)
			{
			}
		}

		public LayerMask m_CollideAgainst;

		[TagField]
		public string m_IgnoreTag;

		public float m_MinimumDistanceFromTarget;

		[Space]
		public bool m_AvoidObstacles;

		public float m_DistanceLimit;

		public float m_CameraRadius;

		public ResolutionStrategy m_Strategy;

		public int m_MaximumEffort;

		public float m_Damping;

		public float m_OptimalTargetDistance;

		private const float PrecisionSlush = 0.001f;

		private RaycastHit[] m_CornerBuffer;

		private const float AngleThreshold = 0.1f;

		private Collider[] mColliderBuffer;

		private SphereCollider mCameraCollider;

		private GameObject mCameraColliderGameObject;

		public List<List<Vector3>> DebugPaths => null;

		public bool IsTargetObscured(ICinemachineCamera vcam)
		{
			return false;
		}

		public bool CameraWasDisplaced(CinemachineVirtualCameraBase vcam)
		{
			return false;
		}

		private void OnValidate()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
		{
		}

		private Vector3 PreserveLignOfSight(ref CameraState state, ref VcamExtraState extra)
		{
			return default(Vector3);
		}

		private bool RaycastIgnoreTag(Ray ray, out RaycastHit hitInfo, float rayLength)
		{
			hitInfo = default(RaycastHit);
			return false;
		}

		private Vector3 PushCameraBack(Vector3 currentPos, Vector3 pushDir, RaycastHit obstacle, Vector3 lookAtPos, Plane startPlane, float targetDistance, int iterations, ref VcamExtraState extra)
		{
			return default(Vector3);
		}

		private bool GetWalkingDirection(Vector3 pos, Vector3 pushDir, RaycastHit obstacle, ref Vector3 outDir)
		{
			return false;
		}

		private float GetPushBackDistance(Ray ray, Plane startPlane, float targetDistance, Vector3 lookAtPos)
		{
			return 0f;
		}

		private float ClampRayToBounds(Ray ray, float distance, Bounds bounds)
		{
			return 0f;
		}

		private Vector3 RespectCameraRadius(Vector3 cameraPos, Vector3 lookAtPos)
		{
			return default(Vector3);
		}

		private void CleanupCameraCollider()
		{
		}

		private bool CheckForTargetObstructions(CameraState state)
		{
			return false;
		}
	}
}
