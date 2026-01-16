using System;
using System.Collections.Generic;
using UnityEngine;

namespace LPWAsset
{
	[Serializable]
	public class LPWReflectionParams
	{
		public bool disablePixelLights;

		public int textureSize;

		public float clipPlaneOffset;

		public LayerMask reflectLayers;

		public LayerMask refractLayers;

		internal WaterMode waterMode;

		internal Dictionary<Camera, Camera> reflCams;

		internal Dictionary<Camera, Camera> refrCams;

		internal RenderTexture reflTex;

		internal RenderTexture refrTex;

		internal WaterMode hwSupport;

		internal int oldReflTexSize;

		internal int oldRefrTexSize;

		internal Dictionary<Camera, float> camState;
	}
}
