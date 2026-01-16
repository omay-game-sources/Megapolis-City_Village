using UnityEngine;

namespace MalbersAnimations
{
	public class Pivots : MonoBehaviour
	{
		public Transform pivot;

		public float multiplier;

		public bool debug;

		public float debugSize;

		public Color DebugColor;

		public bool drawRay;

		public Vector3 GetPivot => default(Vector3);

		public float Y => 0f;

		private void OnDrawGizmos()
		{
		}
	}
}
