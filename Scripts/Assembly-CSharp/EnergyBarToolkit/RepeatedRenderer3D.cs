using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class RepeatedRenderer3D : EnergyBar3DBase
	{
		public enum GrowType
		{
			None = 0,
			Grow = 1,
			Fade = 2,
			Fill = 3
		}

		public enum CutDirection
		{
			LeftToRight = 0,
			TopToBottom = 1,
			RightToLeft = 2,
			BottomToTop = 3
		}

		public Texture2D textureIcon;

		public Texture2D textureSlot;

		public string atlasTextureIconGUID;

		public string atlasTextureSlotGUID;

		public Color tintIcon;

		public Color tintSlot;

		public int repeatCount;

		public Vector2 repeatPositionDelta;

		public float repeatRotationDelta;

		public GrowType growType;

		public MadSprite.FillType fillDirection;

		private List<MadSprite> slotSprites;

		private List<MadSprite> iconSprites;

		private int lastRebuildHash;

		private bool dirty;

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

		public override Rect DrawAreaRect => default(Rect);

		private Color IconTintTransparent => default(Color);

		public event Action<MadSprite> onIconShow
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<MadSprite> onIconHide
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public MadSprite GetSlotSprite(int index)
		{
			return null;
		}

		public MadSprite GetIconSprite(int index)
		{
			return null;
		}

		private new void Start()
		{
		}

		protected override void Update()
		{
		}

		private void UpdateBar()
		{
		}

		private void SetIconVisible(MadSprite sprite)
		{
		}

		private void UpdateSlot(MadSprite sprite)
		{
		}

		private void SetIconInvisible(MadSprite sprite)
		{
		}

		private void UpdateVisible()
		{
		}

		private bool RebuildNeeded()
		{
			return false;
		}

		protected override void Rebuild()
		{
		}

		private void RebuildClear()
		{
		}

		private int RebuildBuild()
		{
			return 0;
		}

		private int BuildTextures(int depth)
		{
			return 0;
		}

		private Vector2 RotateVector(Vector2 v, float degrees)
		{
			return default(Vector2);
		}

		private Vector2 LocalIconOffset(Vector2 iconSize)
		{
			return default(Vector2);
		}

		private Vector2 ComputeDrawAreaSize(Vector2 iconSize)
		{
			return default(Vector2);
		}
	}
}
