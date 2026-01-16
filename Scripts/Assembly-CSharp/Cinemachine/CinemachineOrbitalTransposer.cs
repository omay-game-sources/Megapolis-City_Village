using System;
using UnityEngine;

namespace Cinemachine
{
	[SaveDuringPlay]
	public class CinemachineOrbitalTransposer : CinemachineTransposer
	{
		[Serializable]
		public struct Heading
		{
			public enum HeadingDefinition
			{
				PositionDelta = 0,
				Velocity = 1,
				TargetForward = 2,
				WorldForward = 3
			}

			public HeadingDefinition m_HeadingDefinition;

			public int m_VelocityFilterStrength;

			public float m_HeadingBias;

			public Heading(HeadingDefinition def, int filterStrength, float bias)
			{
				m_HeadingDefinition = default(HeadingDefinition);
				m_VelocityFilterStrength = 0;
				m_HeadingBias = 0f;
			}
		}

		[Serializable]
		public struct Recentering
		{
			public bool m_enabled;

			public float m_RecenterWaitTime;

			public float m_RecenteringTime;

			[SerializeField]
			[HideInInspector]
			private int m_LegacyHeadingDefinition;

			[SerializeField]
			[HideInInspector]
			private int m_LegacyVelocityFilterStrength;

			public Recentering(bool enabled, float recenterWaitTime, float recenteringSpeed)
			{
				m_enabled = false;
				m_RecenterWaitTime = 0f;
				m_RecenteringTime = 0f;
				m_LegacyHeadingDefinition = 0;
				m_LegacyVelocityFilterStrength = 0;
			}

			public void Validate()
			{
			}

			internal bool LegacyUpgrade(ref Heading.HeadingDefinition heading, ref int velocityFilter)
			{
				return false;
			}
		}

		private class HeadingTracker
		{
			private struct Item
			{
				public Vector3 velocity;

				public float weight;

				public float time;
			}

			private Item[] mHistory;

			private int mTop;

			private int mBottom;

			private int mCount;

			private Vector3 mHeadingSum;

			private float mWeightSum;

			private float mWeightTime;

			private Vector3 mLastGoodHeading;

			private static float mDecayExponent;

			public int FilterSize => 0;

			public HeadingTracker(int filterSize)
			{
			}

			private void ClearHistory()
			{
			}

			private static float Decay(float time)
			{
				return 0f;
			}

			public void Add(Vector3 velocity)
			{
			}

			private void PopBottom()
			{
			}

			public void DecayHistory()
			{
			}

			public Vector3 GetReliableHeading()
			{
				return default(Vector3);
			}
		}

		[Space]
		public Heading m_Heading;

		public Recentering m_RecenterToTargetHeading;

		public AxisState m_XAxis;

		[SerializeField]
		[HideInInspector]
		private float m_LegacyRadius;

		[SerializeField]
		[HideInInspector]
		private float m_LegacyHeightOffset;

		[SerializeField]
		[HideInInspector]
		private float m_LegacyHeadingBias;

		[HideInInspector]
		[NoSaveDuringPlay]
		public bool m_HeadingIsSlave;

		private float mLastHeadingAxisInputTime;

		private float mHeadingRecenteringVelocity;

		private Vector3 mLastTargetPosition;

		private HeadingTracker mHeadingTracker;

		private Rigidbody mTargetRigidBody;

		private Quaternion mHeadingPrevFrame;

		private Vector3 mOffsetPrevFrame;

		private Transform PreviousTarget { get; set; }

		protected override void OnValidate()
		{
		}

		public void UpdateHeading(float deltaTime, Vector3 up)
		{
		}

		private void OnVlaidate()
		{
		}

		private void OnEnable()
		{
		}

		public override void MutateCameraState(ref CameraState curState, float deltaTime)
		{
		}

		public override void OnPositionDragged(Vector3 delta)
		{
		}

		private static string GetFullName(GameObject current)
		{
			return null;
		}

		private float GetTargetHeading(float currentHeading, Quaternion targetOrientation, float deltaTime)
		{
			return 0f;
		}
	}
}
