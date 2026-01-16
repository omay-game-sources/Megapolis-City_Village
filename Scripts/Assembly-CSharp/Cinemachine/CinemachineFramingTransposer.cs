using System;
using Cinemachine.Utility;
using UnityEngine;

namespace Cinemachine
{
	[ExecuteInEditMode]
	[SaveDuringPlay]
	public class CinemachineFramingTransposer : CinemachineComponentBase
	{
		public enum FramingMode
		{
			Horizontal = 0,
			Vertical = 1,
			HorizontalAndVertical = 2,
			None = 3
		}

		public enum AdjustmentMode
		{
			ZoomOnly = 0,
			DollyOnly = 1,
			DollyThenZoom = 2
		}

		[NoSaveDuringPlay]
		[HideInInspector]
		public Action OnGUICallback;

		public float m_LookaheadTime;

		public float m_LookaheadSmoothing;

		public float m_XDamping;

		public float m_YDamping;

		public float m_ZDamping;

		[Space]
		public float m_ScreenX;

		public float m_ScreenY;

		public float m_CameraDistance;

		[Space]
		public float m_DeadZoneWidth;

		public float m_DeadZoneHeight;

		public float m_DeadZoneDepth;

		[Space]
		public bool m_UnlimitedSoftZone;

		public float m_SoftZoneWidth;

		public float m_SoftZoneHeight;

		public float m_BiasX;

		public float m_BiasY;

		[Space]
		public FramingMode m_GroupFramingMode;

		public AdjustmentMode m_AdjustmentMode;

		public float m_GroupFramingSize;

		public float m_MaxDollyIn;

		public float m_MaxDollyOut;

		public float m_MinimumDistance;

		public float m_MaximumDistance;

		public float m_MinimumFOV;

		public float m_MaximumFOV;

		public float m_MinimumOrthoSize;

		public float m_MaximumOrthoSize;

		private const float kMinimumCameraDistance = 0.01f;

		private Vector3 m_PreviousCameraPosition;

		private PositionPredictor m_Predictor;

		private float m_prevTargetHeight;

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

		public override bool IsValid => false;

		public override CinemachineCore.Stage Stage => default(CinemachineCore.Stage);

		public Vector3 TrackedPoint { get; private set; }

		public Bounds m_LastBounds { get; private set; }

		public Matrix4x4 m_lastBoundsMatrix { get; private set; }

		public CinemachineTargetGroup TargetGroup => null;

		private void OnValidate()
		{
		}

		public override void MutateCameraState(ref CameraState curState, float deltaTime)
		{
		}

		private Rect ScreenToOrtho(Rect rScreen, float orthoSize, float aspect)
		{
			return default(Rect);
		}

		private Vector3 OrthoOffsetToScreenBounds(Vector3 targetPos2D, Rect screenRect)
		{
			return default(Vector3);
		}

		private float AdjustCameraDepthAndLensForGroupFraming(CinemachineTargetGroup group, float targetZ, ref CameraState curState, float deltaTime)
		{
			return 0f;
		}

		private float GetTargetHeight(Bounds b)
		{
			return 0f;
		}
	}
}
