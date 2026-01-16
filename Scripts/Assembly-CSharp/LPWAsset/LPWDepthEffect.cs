using System.Collections.Generic;
using UnityEngine;

namespace LPWAsset
{
	[ExecuteInEditMode]
	public class LPWDepthEffect : MonoBehaviour
	{
		private static Dictionary<Camera, Camera> depthCams;

		private static Dictionary<Camera, float> camState;

		private static RenderTexture depthTex;

		private static Shader depthShader;

		private bool receiveShadows;

		private static bool recursiveGuard;

		private static bool hideObjects;

		public void Init(bool receiveShadows)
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
	}
}
