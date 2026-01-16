using System;
using UnityEngine;

namespace Cinemachine
{
	[Serializable]
	public struct LensSettings
	{
		public static LensSettings Default;

		public float FieldOfView;

		public float OrthographicSize;

		public float NearClipPlane;

		public float FarClipPlane;

		public float Dutch;

		internal bool Orthographic { get; set; }

		internal float Aspect { get; set; }

		public static LensSettings FromCamera(Camera fromCamera)
		{
			return default(LensSettings);
		}

		public LensSettings(float fov, float orthographicSize, float nearClip, float farClip, float dutch, bool ortho, float aspect)
		{
			FieldOfView = 0f;
			OrthographicSize = 0f;
			NearClipPlane = 0f;
			FarClipPlane = 0f;
			Dutch = 0f;
			Orthographic = false;
			Aspect = 0f;
		}

		public static LensSettings Lerp(LensSettings lensA, LensSettings lensB, float t)
		{
			return default(LensSettings);
		}

		public void Validate()
		{
		}
	}
}
