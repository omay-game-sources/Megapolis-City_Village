using UnityEngine;

namespace MalbersAnimations
{
	[CreateAssetMenu]
	public class TransformAnimation : ScriptableObject
	{
		private static Keyframe[] K;

		public float time;

		public float delay;

		public bool UsePosition;

		public Vector3 Position;

		public AnimationCurve PosCurve;

		public bool SeparateAxisPos;

		public AnimationCurve PosXCurve;

		public AnimationCurve PosYCurve;

		public AnimationCurve PosZCurve;

		public bool UseRotation;

		public Vector3 Rotation;

		public AnimationCurve RotCurve;

		public bool SeparateAxisRot;

		public AnimationCurve RotXCurve;

		public AnimationCurve RotYCurve;

		public AnimationCurve RotZCurve;

		public bool UseScale;

		public Vector3 Scale;

		public AnimationCurve ScaleCurve;
	}
}
