using System.Collections;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public static class MalbersTools
	{
		public static Vector3 DirectionTarget(Transform origin, Transform Target, bool normalized = true)
		{
			return default(Vector3);
		}

		public static Vector3 DirectionTarget(Vector3 origin, Vector3 Target, bool normalized = true)
		{
			return default(Vector3);
		}

		public static float HorizontalAngle(Vector3 From, Vector3 To, Vector3 Up)
		{
			return 0f;
		}

		public static Vector3 DirectionFromCamera(Transform origin, float x, float y, out RaycastHit hit, LayerMask hitmask)
		{
			hit = default(RaycastHit);
			return default(Vector3);
		}

		public static Vector3 DirectionFromCamera(Transform origin, Vector3 ScreenPoint, out RaycastHit hit, LayerMask hitmask)
		{
			hit = default(RaycastHit);
			return default(Vector3);
		}

		public static Vector3 DirectionFromCamera(Transform origin)
		{
			return default(Vector3);
		}

		public static Vector3 DirectionFromCamera(Transform origin, Vector3 ScreenCenter)
		{
			return default(Vector3);
		}

		public static RaycastHit RayCastHitToCenter(Transform origin, Vector3 ScreenCenter)
		{
			return default(RaycastHit);
		}

		public static Vector3 DirectionFromCameraNoRayCast(Vector3 ScreenCenter)
		{
			return default(Vector3);
		}

		public static RaycastHit RayCastHitToCenter(Transform origin)
		{
			return default(RaycastHit);
		}

		public static float AngleAroundAxis(Vector3 dirA, Vector3 dirB, Vector3 axis)
		{
			return 0f;
		}

		public static IEnumerator AlignTransformsC(Transform t1, Transform t2, float time, bool Position = true, bool Rotation = true, AnimationCurve curve = null)
		{
			return null;
		}

		public static IEnumerator AlignTransformsC(Transform t1, Quaternion rotation, float time, AnimationCurve curve = null)
		{
			return null;
		}

		public static IEnumerator AlignLookAtTransform(Transform t1, Transform t2, float time, AnimationCurve curve = null)
		{
			return null;
		}

		public static bool FindAnimatorParameter(Animator animator, AnimatorControllerParameterType type, string ParameterName)
		{
			return false;
		}

		public static bool FindAnimatorParameter(Animator animator, AnimatorControllerParameterType type, int hash)
		{
			return false;
		}
	}
}
