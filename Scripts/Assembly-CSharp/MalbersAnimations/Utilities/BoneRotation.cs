using System;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public class BoneRotation
	{
		public Transform bone;

		public Vector3 offset;

		public float weight;

		internal Quaternion initialRotation;
	}
}
