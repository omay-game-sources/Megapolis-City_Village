using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadFont : MonoBehaviour
	{
		public class Glyph
		{
			public float x;

			public float y;

			public float width;

			public float height;

			public int widthPx;

			public int heightPx;

			public float xAdvance;

			public float xOffset;

			public float yOffset;

			public float uMin => 0f;

			public float uMax => 0f;

			public float vMin => 0f;

			public float vMax => 0f;

			public override string ToString()
			{
				return null;
			}
		}

		public enum CreateStatus
		{
			None = 0,
			Ok = 1,
			TooMuchGlypsDefined = 2,
			TooMuchGlypsFound = 3
		}

		public enum InputType
		{
			TextureAndGlyphList = 0,
			Bitmap = 1
		}

		public InputType inputType;

		public Texture2D texture;

		public bool forceWhite;

		public string glyphs;

		public int linesCount;

		public float fillFactorTolerance;

		public TextAsset fntFile;

		public CreateStatus createStatus;

		public bool created;

		public Material material;

		public string dimensions;

		private MadFontData _data;

		public MadFontData data => null;

		public float textureAspect => 0f;

		public bool initialized { get; private set; }

		public bool dirty { get; set; }

		public override int GetHashCode()
		{
			return 0;
		}

		public Glyph GlyphFor(char c)
		{
			return null;
		}

		private Glyph Space()
		{
			return null;
		}
	}
}
