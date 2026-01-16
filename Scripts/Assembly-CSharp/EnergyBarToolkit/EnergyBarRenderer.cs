using System;
using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class EnergyBarRenderer : EnergyBarOnGUIBase
	{
		public enum RotatePoint
		{
			VisibleAreaCenter = 0,
			TextureCenter = 1,
			CustomPoint = 2
		}

		public class BadTextureException : Exception
		{
			public BadTextureException()
			{
			}

			public BadTextureException(string message)
			{
			}
		}

		public delegate void EdgeEffectFunction(Vector2 edgePosition);

		public static readonly Color Transparent;

		public Vector2 screenPosition;

		public bool screenPositionNormalized;

		public Vector2 size;

		private Vector2 sizeReal;

		private Vector2 screenPositionReal;

		public Texture2D textureBackground;

		public Color textureBackgroundColor;

		public Texture2D textureBar;

		private Texture2D _textureBar;

		public ColorType textureBarColorType;

		public Color textureBarColor;

		public Gradient textureBarGradient;

		public Texture2D textureForeground;

		public Color textureForegroundColor;

		public GrowDirection growDirection;

		public RotatePoint radialRotatePoint;

		public Vector2 radialCustomCenter;

		public float radialOffset;

		public float radialLength;

		private Rect textureBarVisibleBounds;

		private Rect textureBarVisibleBoundsOrig;

		public bool effectBlink;

		public float effectBlinkValue;

		public float effectBlinkRatePerSecond;

		public Color effectBlinkColor;

		private float effectBlinkAccum;

		private bool effectBlinkVisible;

		public bool effectEdge;

		public Texture2D effectEdgeTexture;

		public float effectEdgeIn;

		public float effectEdgeOut;

		public float effectEdgeRotateAngle;

		public EdgeEffectFunction edgeEffectFunction;

		[SerializeField]
		private bool sizeNormalized;

		[SerializeField]
		private bool screenPositionCalculateSize;

		private Vector2 ScreenPositionPixels => default(Vector2);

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

		private void OnValidate()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void Start()
		{
		}

		private void Upgrade_169_171()
		{
		}

		private void UpdateSize()
		{
		}

		protected override void Update()
		{
		}

		private bool IsValid()
		{
			return false;
		}

		public new void OnGUI()
		{
		}

		private Color GetTextureBarColor()
		{
			return default(Color);
		}

		private Color GetTextureBurnColor()
		{
			return default(Color);
		}

		private void DrawBar(float value, Color color, Texture2D texture)
		{
		}

		private Rect TexCoordsForEnergyBar(Rect energyBounds)
		{
			return default(Rect);
		}

		private Rect toAbsolute(Rect rect)
		{
			return default(Rect);
		}

		private void GUIDrawEdgeEffect()
		{
		}

		private void GUIDrawEdgeEffectFun(Vector2 position)
		{
		}

		private Vector2 EdgePosition()
		{
			return default(Vector2);
		}
	}
}
