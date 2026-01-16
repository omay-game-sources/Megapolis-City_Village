using UnityEngine;

namespace LPWAsset
{
	public static class Displacement
	{
		private static float _Scale_;

		private static float _TexSize_;

		private static float _Stretch;

		private static float _Length;

		private static float _Height_;

		private static float _RHeight_;

		private static Vector4 _Direction_;

		private static Texture2D _NoiseTex;

		private static bool wavesHQ;

		public static float Get(Vector3 position, Material waterMaterial)
		{
			return 0f;
		}

		private static float noise(Vector2 x)
		{
			return 0f;
		}

		private static float noiseLQ(Vector2 uv)
		{
			return 0f;
		}

		private static void gerstner(ref Vector3 p, float phase)
		{
		}

		private static float ripple(Vector2 p, float phase)
		{
			return 0f;
		}

		private static float hash(float n)
		{
			return 0f;
		}

		private static float frac(float x)
		{
			return 0f;
		}

		private static Vector2 frac(Vector2 v)
		{
			return default(Vector2);
		}

		private static float floor(float x)
		{
			return 0f;
		}

		private static Vector2 floor(Vector2 v)
		{
			return default(Vector2);
		}
	}
}
