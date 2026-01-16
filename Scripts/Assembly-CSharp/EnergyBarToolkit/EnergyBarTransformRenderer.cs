using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class EnergyBarTransformRenderer : EnergyBarOnGUIBase
	{
		public enum TransformType
		{
			Translate = 0,
			Scale = 1,
			Rotate = 2
		}

		public Vector2 screenPosition;

		public bool screenPositionNormalized;

		public Vector2 size;

		private Vector2 sizeReal;

		private Vector2 sizeOrig;

		private Vector2 screenPositionReal;

		public Tex textureObject;

		public bool transformTranslate;

		public bool transformRotate;

		public bool transformScale;

		public Vector2 transformAnchor;

		public TranslateFunction translateFunction;

		public RotateFunction rotateFunction;

		public ScaleFunction scaleFunction;

		[SerializeField]
		private bool sizeNormalized;

		[SerializeField]
		private bool screenPositionCalculateSize;

		public override Rect DrawAreaRect => default(Rect);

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

		private new void Start()
		{
		}

		private void Upgrade_169_171()
		{
		}

		protected override void Update()
		{
		}

		private void UpdateSize()
		{
		}

		private Texture2D AnyBackgroundOrForegroundTexture()
		{
			return null;
		}

		private Texture2D AnyBackgroundTexture()
		{
			return null;
		}

		private Texture2D AnyForegroundTexture()
		{
			return null;
		}

		public new void OnGUI()
		{
		}

		private void DrawObject()
		{
		}
	}
}
