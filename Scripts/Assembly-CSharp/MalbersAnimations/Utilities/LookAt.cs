using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class LookAt : MonoBehaviour, IAnimatorListener
	{
		public bool active;

		public bool UseCamera;

		public Transform Target;

		[Space]
		public float LimitAngle;

		public float Smoothness;

		public Vector3 UpVector;

		private float currentSmoothness;

		[Space]
		public BoneRotation[] Bones;

		private Transform cam;

		protected float angle;

		protected Vector3 direction;

		public bool debug;

		private bool hasTarget;

		private bool AnimatorOnAnimatePhysics;

		private float moreRestore;

		public Vector3 Direction
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public bool IsAiming => false;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		public void EnableLookAt(bool value)
		{
		}

		private void LookAtBoneSet()
		{
		}

		private void LookAtBoneSet_AnimatePhysics()
		{
		}

		public virtual void NoTarget()
		{
		}

		public virtual void OnAnimatorBehaviourMessage(string message, object value)
		{
		}
	}
}
