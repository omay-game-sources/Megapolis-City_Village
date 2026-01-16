using System;
using Cinemachine.Utility;
using UnityEngine;

namespace Cinemachine
{
	[ExecuteInEditMode]
	[SaveDuringPlay]
	public class CinemachineComposer : CinemachineComponentBase
	{
		[NoSaveDuringPlay]
		[HideInInspector]
		public Action OnGUICallback;

		public Vector3 m_TrackedObjectOffset;

		public float m_LookaheadTime;

		public float m_LookaheadSmoothing;

		[Space]
		public float m_HorizontalDamping;

		public float m_VerticalDamping;

		[Space]
		public float m_ScreenX;

		public float m_ScreenY;

		public float m_DeadZoneWidth;

		public float m_DeadZoneHeight;

		public float m_SoftZoneWidth;

		public float m_SoftZoneHeight;

		public float m_BiasX;

		public float m_BiasY;

		private Vector3 m_CameraPosPrevFrame;

		private Vector3 m_LookAtPrevFrame;

		private Vector2 m_ScreenOffsetPrevFrame;

		private Quaternion m_CameraOrientationPrevFrame;

		private PositionPredictor m_Predictor;

		public override bool IsValid => false;

		public override CinemachineCore.Stage Stage => default(CinemachineCore.Stage);

		public Vector3 TrackedPoint { get; private set; }

		public Rect SoftGuideRect
		{
			get
			{
				return default(Rect);
			}
			set
			{
			}
		}

		public Rect HardGuideRect
		{
			get
			{
				return default(Rect);
			}
			set
			{
			}
		}

		protected virtual Vector3 GetLookAtPointAndSetTrackedPoint(Vector3 lookAt)
		{
			return default(Vector3);
		}

		public override void PrePipelineMutateCameraState(ref CameraState curState)
		{
		}

		public override void MutateCameraState(ref CameraState curState, float deltaTime)
		{
		}

		private Rect ScreenToFOV(Rect rScreen, float fov, float fovH, float aspect)
		{
			return default(Rect);
		}

		private bool RotateToScreenBounds(ref CameraState state, Rect screenRect, ref Quaternion rigOrientation, float fov, float fovH, float deltaTime)
		{
			return false;
		}

		private bool ClampVerticalBounds(ref Rect r, Vector3 dir, Vector3 up, float fov)
		{
			return false;
		}
	}
}
