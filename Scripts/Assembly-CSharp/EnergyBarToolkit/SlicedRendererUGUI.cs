using UnityEngine;
using UnityEngine.UI;

namespace EnergyBarToolkit
{
	[SelectionBase]
	[ExecuteInEditMode]
	public class SlicedRendererUGUI : EnergyBarUGUIBase
	{
		public enum BlinkOperator
		{
			LessThan = 0,
			LessOrEqual = 1,
			GreaterThan = 2,
			GreaterOrEqual = 3
		}

		public Sprite spriteBar;

		public ColorType spriteBarColorType;

		public Color spriteBarColor;

		public UnityEngine.Gradient spriteBarGradient;

		public float spriteBarMinSize;

		public GrowDirection growDirection;

		public Vector3 barImageScale;

		public Vector3 barImageOffset;

		public bool effectBlink;

		public float effectBlinkValue;

		public float effectBlinkRatePerSecond;

		public Color effectBlinkColor;

		public BlinkOperator effectBlinkOperator;

		[SerializeField]
		private int lastRebuildHash;

		[SerializeField]
		private bool dirty;

		[SerializeField]
		private Image imageBar;

		[SerializeField]
		private Image imageBurn;

		private float _effectBlinkAccum;

		public bool forceBlinking { get; set; }

		private bool Blink { get; set; }

		public override void SetNativeSize()
		{
		}

		public bool GrowDirectionSupportedByFollowEffect(GrowDirection growDirection)
		{
			return false;
		}

		protected override void Start()
		{
		}

		protected override void Update()
		{
		}

		private void UpdateSize()
		{
		}

		private void UpdateNonIntrusive()
		{
		}

		private void UpdateBarScaleAndOffset()
		{
		}

		private void UpdateBarOffset()
		{
		}

		private void UpdateBarOffset(Image bar)
		{
		}

		private void UpdateValue()
		{
		}

		private void SetBarValue(Image image, float valueF)
		{
		}

		private void UpdateBlinkEffect()
		{
		}

		private bool CanBlink()
		{
			return false;
		}

		private void UpdateBurnEffect()
		{
		}

		private Color GetBurnColor()
		{
			return default(Color);
		}

		private void UpdateColor()
		{
		}

		private Color ComputeBarColor()
		{
			return default(Color);
		}

		public void UpdateRebuild()
		{
		}

		private bool RebuildNeeded()
		{
			return false;
		}

		private void Rebuild()
		{
		}

		private void BuildBurnBar()
		{
		}

		private void BuildBar()
		{
		}

		protected override Image.Type GetImageType()
		{
			return default(Image.Type);
		}
	}
}
