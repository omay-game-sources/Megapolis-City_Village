using System;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public struct DeltaTransform
	{
		public Vector3 LocalPosition;

		public Vector3 LocalEulerAngles;

		public Vector3 Position;

		public Vector3 EulerAngles;

		public Quaternion Rotation;

		public Quaternion LocalRotation;

		public Vector3 lossyScale;

		public Vector3 LocalScale;

		public void StoreTransform(Transform transform)
		{
		}

		public void RestoreTransform(Transform transform)
		{
		}

		public void RestoreLocalTransform(Transform transform)
		{
		}
	}
}
