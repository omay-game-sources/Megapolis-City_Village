using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Cinemachine
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[SaveDuringPlay]
	public class CinemachineBrain : MonoBehaviour
	{
		public enum UpdateMethod
		{
			FixedUpdate = 0,
			LateUpdate = 1,
			SmartUpdate = 2
		}

		[Serializable]
		public class BrainEvent : UnityEvent<CinemachineBrain>
		{
		}

		[Serializable]
		public class VcamEvent : UnityEvent<ICinemachineCamera>
		{
		}

		private class OverrideStackFrame
		{
			public int id;

			public ICinemachineCamera camera;

			public CinemachineBlend blend;

			public float deltaTime;

			public float timeOfOverride;

			public bool Active => false;

			public bool Expired => false;
		}

		public bool m_ShowDebugText;

		public bool m_ShowCameraFrustum;

		public bool m_IgnoreTimeScale;

		public Transform m_WorldUpOverride;

		public UpdateMethod m_UpdateMethod;

		[CinemachineBlendDefinitionProperty]
		public CinemachineBlendDefinition m_DefaultBlend;

		public CinemachineBlenderSettings m_CustomBlends;

		private Camera m_OutputCamera;

		public BrainEvent m_CameraCutEvent;

		public VcamEvent m_CameraActivatedEvent;

		internal static BrainEvent sPostProcessingHandler;

		private ICinemachineCamera mActiveCameraPreviousFrame;

		private ICinemachineCamera mOutgoingCameraPreviousFrame;

		private CinemachineBlend mActiveBlend;

		private bool mPreviousFrameWasOverride;

		private List<OverrideStackFrame> mOverrideStack;

		private int mNextOverrideId;

		private OverrideStackFrame mOverrideBlendFromNothing;

		private WaitForFixedUpdate mWaitForFixedUpdate;

		private static int msCurrentFrame;

		private static int msFirstBrainObjectId;

		private static int msSubframes;

		public Camera OutputCamera => null;

		internal Component PostProcessingComponent { get; set; }

		public static ICinemachineCamera SoloCamera { get; set; }

		public Vector3 DefaultWorldUp => default(Vector3);

		public bool IsBlending => false;

		public CinemachineBlend ActiveBlend => null;

		public ICinemachineCamera ActiveVirtualCamera => null;

		public CameraState CurrentCameraState { get; private set; }

		public static Color GetSoloGUIColor()
		{
			return default(Color);
		}

		private OverrideStackFrame GetOverrideFrame(int id)
		{
			return null;
		}

		private OverrideStackFrame GetNextActiveFrame(int overrideId)
		{
			return null;
		}

		private OverrideStackFrame GetActiveOverride()
		{
			return null;
		}

		internal int SetCameraOverride(int overrideId, ICinemachineCamera camA, ICinemachineCamera camB, float weightB, float deltaTime)
		{
			return 0;
		}

		internal void ReleaseCameraOverride(int overrideId)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private IEnumerator AfterPhysics()
		{
			return null;
		}

		private void LateUpdate()
		{
		}

		private float GetEffectiveDeltaTime(bool fixedDelta)
		{
			return 0f;
		}

		private void UpdateVirtualCameras(CinemachineCore.UpdateFilter updateFilter, float deltaTime)
		{
		}

		private void ProcessActiveCamera(float deltaTime)
		{
		}

		public bool IsLive(ICinemachineCamera vcam)
		{
			return false;
		}

		private bool IsLiveItself(ICinemachineCamera vcam)
		{
			return false;
		}

		private ICinemachineCamera TopCameraFromPriorityQueue()
		{
			return null;
		}

		private AnimationCurve LookupBlendCurve(ICinemachineCamera fromKey, ICinemachineCamera toKey, out float duration)
		{
			duration = default(float);
			return null;
		}

		private CinemachineBlend CreateBlend(ICinemachineCamera camA, ICinemachineCamera camB, AnimationCurve blendCurve, float duration, CinemachineBlend activeBlend)
		{
			return null;
		}

		private void PushStateToUnityCamera(CameraState state, ICinemachineCamera vcam)
		{
		}

		private void AddSubframe()
		{
		}

		internal static int GetSubframeCount()
		{
			return 0;
		}
	}
}
