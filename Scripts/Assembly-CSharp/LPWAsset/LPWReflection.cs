using UnityEngine;

namespace LPWAsset
{
	[ExecuteInEditMode]
	public class LPWReflection : MonoBehaviour
	{
		private static LPWReflectionParams p;

		private static bool recursiveGuard;

		private static bool hideObjects;

		public void Init(LPWReflectionParams params_, bool enableReflection, bool enableRefraction)
		{
		}

		public void OnWillRenderObject()
		{
		}

		private void OnDisable()
		{
		}

		public void Destroy_(Object o)
		{
		}

		private void UpdateCameraModes(Camera src, Camera dest)
		{
		}

		private void CreateWaterObjects(Camera currentCamera, out Camera reflectionCamera, out Camera refractionCamera)
		{
			reflectionCamera = null;
			refractionCamera = null;
		}

		private WaterMode GetWaterMode()
		{
			return default(WaterMode);
		}

		private WaterMode FindHardwareWaterSupport()
		{
			return default(WaterMode);
		}

		private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
		{
			return default(Vector4);
		}

		private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
		{
		}
	}
}
