using UnityEngine;

namespace ControlFreak2Test
{
	public class CF2MoveObject : MonoBehaviour
	{
		public enum WorldPlane
		{
			XZ = 0,
			XY = 1,
			ZY = 2
		}

		public string horzAxis;

		public string vertAxis;

		private Rigidbody rigidBody;

		public WorldPlane plane;

		private int horzAxisId;

		private int vertAxisId;

		public float speed;

		public float debugAngle;

		public Camera debugCam;

		private void OnEnable()
		{
		}

		private void FixedUpdate()
		{
		}

		public static Vector3 GetWorldVecFromCamera(Transform camTr, float x, float y, WorldPlane plane)
		{
			return default(Vector3);
		}

		public static float GetJoyAngleAndTilt(Transform camTr, float x, float y, WorldPlane plane, out float tilt)
		{
			tilt = default(float);
			return 0f;
		}

		public static Vector3 AngleToWorldVec(float angle, WorldPlane plane)
		{
			return default(Vector3);
		}

		public static Vector3 RotateVecOnPlane(Vector3 v, float angle, WorldPlane plane)
		{
			return default(Vector3);
		}
	}
}
