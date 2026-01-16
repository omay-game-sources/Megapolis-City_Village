using System;
using UnityEngine;

namespace Cinemachine
{
	[SaveDuringPlay]
	[ExecuteInEditMode]
	public class CinemachineTargetGroup : MonoBehaviour
	{
		[Serializable]
		public struct Target
		{
			public Transform target;

			public float weight;

			public float radius;
		}

		public enum PositionMode
		{
			GroupCenter = 0,
			GroupAverage = 1
		}

		public enum RotationMode
		{
			Manual = 0,
			GroupAverage = 1
		}

		public enum UpdateMethod
		{
			Update = 0,
			FixedUpdate = 1,
			LateUpdate = 2
		}

		public PositionMode m_PositionMode;

		public RotationMode m_RotationMode;

		public UpdateMethod m_UpdateMethod;

		[NoSaveDuringPlay]
		public Target[] m_Targets;

		private float m_lastRadius;

		public Bounds BoundingBox => default(Bounds);

		public bool IsEmpty => false;

		public Bounds GetViewSpaceBoundingBox(Matrix4x4 mView)
		{
			return default(Bounds);
		}

		private Vector3 CalculateAveragePosition(out float averageWeight)
		{
			averageWeight = default(float);
			return default(Vector3);
		}

		private Quaternion CalculateAverageOrientation()
		{
			return default(Quaternion);
		}

		private void OnValidate()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void UpdateTransform()
		{
		}
	}
}
