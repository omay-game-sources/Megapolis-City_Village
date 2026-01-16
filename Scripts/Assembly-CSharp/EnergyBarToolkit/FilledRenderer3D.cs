using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class FilledRenderer3D : EnergyBar3DBase
	{
		public Texture2D textureBar;

		public string atlasTextureBarGUID;

		public ColorType textureBarColorType;

		public Color textureBarColor;

		public Gradient textureBarGradient;

		public GrowDirection growDirection;

		public float radialOffset;

		public float radialLength;

		public bool effectBlink;

		public float effectBlinkValue;

		public float effectBlinkRatePerSecond;

		public Color effectBlinkColor;

		public bool effectFollow;

		public Object effectFollowObject;

		public AnimationCurve effectFollowScaleX;

		public AnimationCurve effectFollowScaleY;

		public AnimationCurve effectFollowScaleZ;

		public AnimationCurve effectFollowRotation;

		public Gradient effectFollowColor;

		[SerializeField]
		private bool effectFollowDefaultsSet;

		private MadSprite effectFollowSprite;

		private int lastRebuildHash;

		private bool dirty;

		private MadSprite spriteBar;

		private MadSprite spriteBurnBar;

		private float _effectBlinkAccum;

		public override Pivot pivot
		{
			get
			{
				return default(Pivot);
			}
			set
			{
			}
		}

		public bool forceBlinking { get; set; }

		private bool Blink { get; set; }

		private Color BarColor => default(Color);

		private Color BurnColor => default(Color);

		public override Rect DrawAreaRect => default(Rect);

		protected override void OnEnable()
		{
		}

		protected override void Update()
		{
		}

		private void UpdateBlinkEffect()
		{
		}

		private void UpdateBar()
		{
		}

		private void UpdatePivot()
		{
		}

		private void UpdateFollowEffect()
		{
		}

		private bool RebuildNeeded()
		{
			return false;
		}

		protected override void Rebuild()
		{
		}

		private MadSprite.FillType ToFillType(GrowDirection growDirection)
		{
			return default(MadSprite.FillType);
		}

		public bool GrowDirectionSupportedByFollowEffect(GrowDirection growDirection)
		{
			return false;
		}

		private Vector2 EdgePosition()
		{
			return default(Vector2);
		}

		private Vector2 ComputeOffset()
		{
			return default(Vector2);
		}
	}
}
