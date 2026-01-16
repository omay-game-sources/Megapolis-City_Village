using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadPanel : MadNode
	{
		public delegate void Event1<T>(T t);

		public enum RenderMode
		{
			Legacy = 0,
			DepthBased = 1
		}

		private static List<MadPanel> panels;

		public RenderMode renderMode;

		public bool halfPixelOffset;

		public bool hideInvisibleSprites;

		[NonSerialized]
		public bool ignoreInput;

		[NonSerialized]
		public HashSet<MadSprite> sprites;

		private MadMaterialStore _materialStore;

		[HideInInspector]
		private MadSprite _focusedSprite;

		private int _focusedSpriteModCount;

		private Camera _currentCamera;

		private HashSet<MadSprite> hoverSprites;

		private bool haveTouch;

		private HashSet<MadSprite> touchDownSprites;

		public MadMaterialStore materialStore
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public MadSprite focusedSprite
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Camera currentCamera => null;

		public event Event1<MadSprite> onFocusChanged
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

		private void OnGUI()
		{
		}

		public Vector3 WorldToPanel(Camera worldCamera, Vector3 worldPos)
		{
			return default(Vector3);
		}

		private void OnEnable()
		{
		}

		private void Unity5Check()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void UpdateInput()
		{
		}

		private void UpdateTouchInput()
		{
		}

		private void UpdateMouseInput()
		{
		}

		private bool IsDragging(MadSprite sprite)
		{
			return false;
		}

		private List<MadSprite> AllSpritesForScreenPoint(Vector2 point)
		{
			return null;
		}

		public static MadPanel FirstOrNull(Transform currentTransform)
		{
			return null;
		}

		public static MadPanel UniqueOrNull()
		{
			return null;
		}

		public static MadPanel[] All()
		{
			return null;
		}
	}
}
