using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadText : MadSprite
	{
		public enum Align
		{
			Left = 0,
			Center = 1,
			Right = 2
		}

		public MadFont font;

		public MadAtlas atlas;

		public string text;

		public Align align;

		public float scale;

		public float letterSpacing;

		public bool wordWrap;

		public float wordWrapLength;

		private int hash;

		private int linesCount;

		private Rect bounds;

		private List<string> lines;

		private List<float> lineWidths;

		[SerializeField]
		public string fontTextureGUID;

		public override Rect GetBounds()
		{
			return default(Rect);
		}

		private void UpdateTextIfNeeded()
		{
		}

		private void UpdateText()
		{
		}

		private void UpdateCollider()
		{
		}

		private float LineWidth(string text)
		{
			return 0f;
		}

		private List<string> WordWrap(string text, float lineWidth)
		{
			return null;
		}

		private string Join(string[] words, int index, int count, string glue)
		{
			return null;
		}

		private Rect GlyphBounds(MadFont.Glyph g, out float xAdvance)
		{
			xAdvance = default(float);
			return default(Rect);
		}

		public override bool CanDraw()
		{
			return false;
		}

		public override Material GetMaterial()
		{
			return null;
		}

		private Material GetFontMaterial()
		{
			return null;
		}

		public override void DrawOn(ref MadList<Vector3> vertices, ref MadList<Color32> colors, ref MadList<Vector2> uv, ref MadList<int> triangles, out Material material)
		{
			material = null;
		}

		private Vector2 FixUV(Vector2 uv, MadAtlas.Item item)
		{
			return default(Vector2);
		}
	}
}
