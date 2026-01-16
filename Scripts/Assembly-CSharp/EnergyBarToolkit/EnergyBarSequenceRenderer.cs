using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class EnergyBarSequenceRenderer : EnergyBarOnGUIBase
	{
		public enum Method
		{
			Grid = 0,
			Sequence = 1
		}

		public Vector2 position;

		public bool positionNormalized;

		public Vector2 size;

		public Color color;

		public Method method;

		public Texture2D gridTexture;

		public int gridWidth;

		public int gridHeight;

		public bool frameCountManual;

		public int frameCount;

		public Texture2D[] sequence;

		[SerializeField]
		private bool sizeNormalized;

		[SerializeField]
		private bool sizeCalculate;

		private Vector2 PositionPixels => default(Vector2);

		public override Vector2 SizePixels
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public override Vector2 TextureSizePixels => default(Vector2);

		public override Rect DrawAreaRect => default(Rect);

		private new void Start()
		{
		}

		private void Upgrade_169_171()
		{
		}

		protected override void Update()
		{
		}

		private new void OnGUI()
		{
		}

		private void FixValues()
		{
		}

		public bool IsValid()
		{
			return false;
		}

		public Texture2D GetTexture(out Rect texCoords)
		{
			texCoords = default(Rect);
			return null;
		}

		private Texture2D GetTextureGrid(out Rect texCoords)
		{
			texCoords = default(Rect);
			return null;
		}

		private Texture2D GetTextureSequence(out Rect texCoords)
		{
			texCoords = default(Rect);
			return null;
		}

		private int Index(int size)
		{
			return 0;
		}
	}
}
