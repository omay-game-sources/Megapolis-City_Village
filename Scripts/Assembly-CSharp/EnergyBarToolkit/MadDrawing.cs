using UnityEngine;

namespace EnergyBarToolkit
{
	public static class MadDrawing
	{
		private static Texture2D _aaLineTex;

		private static Texture2D _lineTex;

		private static Texture2D adLineTex => null;

		private static Texture2D lineTex => null;

		private static void DrawLineMac(Vector2 pointA, Vector2 pointB, Color color, float width, bool antiAlias)
		{
		}

		private static void DrawLineWindows(Vector2 pointA, Vector2 pointB, Color color, float width, bool antiAlias)
		{
		}

		public static void DrawLine(Vector2 pointA, Vector2 pointB, Color color, float width, bool antiAlias)
		{
		}

		public static void BezierLine(Vector2 start, Vector2 startTangent, Vector2 end, Vector2 endTangent, Color color, float width, bool antiAlias, int segments)
		{
		}

		private static Vector2 cubeBezier(Vector2 s, Vector2 st, Vector2 e, Vector2 et, float t)
		{
			return default(Vector2);
		}

		private static Matrix4x4 translationMatrix(Vector3 v)
		{
			return default(Matrix4x4);
		}
	}
}
