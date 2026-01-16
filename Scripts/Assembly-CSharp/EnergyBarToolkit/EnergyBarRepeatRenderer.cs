using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class EnergyBarRepeatRenderer : EnergyBarOnGUIBase
	{
		public enum Effect
		{
			None = 0,
			GrowIn = 1,
			FadeOut = 2,
			Cut = 3
		}

		public enum CutDirection
		{
			LeftToRight = 0,
			TopToBottom = 1,
			RightToLeft = 2,
			BottomToTop = 3
		}

		private static readonly Vector2 DefaultPositionDelta;

		public Texture2D icon;

		public Color iconColor;

		public Texture2D iconSlot;

		public Color iconSlotColor;

		public Vector2 iconSize;

		public Vector2 startPosition;

		public bool startPositionNormalized;

		public int repeatCount;

		public Vector2 positionDelta;

		public Effect effect;

		public CutDirection cutDirection;

		[SerializeField]
		private bool iconSizeNormalized;

		[SerializeField]
		private bool positionDeltaNormalized;

		[SerializeField]
		private bool iconSizeCalculate;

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

		private Vector2 StartPositionPixels => default(Vector2);

		private Vector2 PositionDeltaPixels => default(Vector2);

		public override Vector2 TextureSizePixels => default(Vector2);

		public override Rect DrawAreaRect => default(Rect);

		private new void Start()
		{
		}

		private void Upgrade_169_170()
		{
		}

		protected override void Update()
		{
		}

		private void FixValues()
		{
		}

		private new void OnGUI()
		{
		}

		private bool IsValid()
		{
			return false;
		}

		private Rect Resize(Rect rect, float factor)
		{
			return default(Rect);
		}
	}
}
