using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cinemachine
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class CinemachineStateDrivenCamera : CinemachineVirtualCameraBase
	{
		[Serializable]
		public struct Instruction
		{
			public int m_FullHash;

			public CinemachineVirtualCameraBase m_VirtualCamera;

			public float m_ActivateAfter;

			public float m_MinDuration;
		}

		[Serializable]
		public struct ParentHash
		{
			public int m_Hash;

			public int m_ParentHash;

			public ParentHash(int h, int p)
			{
				m_Hash = 0;
				m_ParentHash = 0;
			}
		}

		[NoSaveDuringPlay]
		public Transform m_LookAt;

		[NoSaveDuringPlay]
		public Transform m_Follow;

		[Space]
		public Animator m_AnimatedTarget;

		public int m_LayerIndex;

		public bool m_ShowDebugText;

		public bool m_EnableAllChildCameras;

		[SerializeField]
		[HideInInspector]
		[NoSaveDuringPlay]
		public CinemachineVirtualCameraBase[] m_ChildCameras;

		public Instruction[] m_Instructions;

		[CinemachineBlendDefinitionProperty]
		public CinemachineBlendDefinition m_DefaultBlend;

		public CinemachineBlenderSettings m_CustomBlends;

		[HideInInspector]
		[SerializeField]
		public ParentHash[] m_ParentHash;

		private CameraState m_State;

		private float mActivationTime;

		private Instruction mActiveInstruction;

		private float mPendingActivationTime;

		private Instruction mPendingInstruction;

		private CinemachineBlend mActiveBlend;

		private Dictionary<int, int> mInstructionDictionary;

		private Dictionary<int, int> mStateParentLookup;

		private List<AnimatorClipInfo> m_clipInfoList;

		public override string Description => null;

		public ICinemachineCamera LiveChild { get; set; }

		public override ICinemachineCamera LiveChildOrSelf => null;

		public override CameraState State => default(CameraState);

		public override Transform LookAt
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override Transform Follow
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public CinemachineVirtualCameraBase[] ChildCameras => null;

		public bool IsBlending => false;

		public override bool IsLiveChild(ICinemachineCamera vcam)
		{
			return false;
		}

		public override void RemovePostPipelineStageHook(OnPostPipelineStageDelegate d)
		{
		}

		public override void UpdateCameraState(Vector3 worldUp, float deltaTime)
		{
		}

		protected override void OnEnable()
		{
		}

		public void OnTransformChildrenChanged()
		{
		}

		public static string CreateFakeHashName(int parentHash, string stateName)
		{
			return null;
		}

		private void InvalidateListOfChildren()
		{
		}

		private void UpdateListOfChildren()
		{
		}

		public void ValidateInstructions()
		{
		}

		private CinemachineVirtualCameraBase ChooseCurrentCamera(float deltaTime)
		{
			return null;
		}

		private int GetClipHash(int hash, List<AnimatorClipInfo> clips)
		{
			return 0;
		}

		private AnimationCurve LookupBlendCurve(ICinemachineCamera fromKey, ICinemachineCamera toKey, out float duration)
		{
			duration = default(float);
			return null;
		}

		private CinemachineBlend CreateBlend(ICinemachineCamera camA, ICinemachineCamera camB, AnimationCurve blendCurve, float duration, CinemachineBlend activeBlend, float deltaTime)
		{
			return null;
		}
	}
}
